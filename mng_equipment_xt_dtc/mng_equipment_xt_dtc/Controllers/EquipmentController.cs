using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mng_equipment_xt_dtc.Models;
using mng_equipment_xt_dtc.Models.Entities;

namespace mng_equipment_xt_dtc.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly XtMngEuipmentContext _context;

        public EquipmentController(XtMngEuipmentContext context)
        {
            _context = context;
        }

        // GET: Equipment
        public async Task<IActionResult> Index()
        {
            //test get dept
            var lstDept = await _context.BoPhans.ToListAsync();
            ViewBag.LstDept = lstDept;
            //test get type
            var lstType = await _context.MngEqEquipmentTypes.ToListAsync();
            ViewBag.LstType = lstType;
            //get user
            var lstUser = await _context.NhanViens.ToListAsync();
            ViewBag.LstUser = lstUser;
            //var xtMngEuipmentContext = _context.MngEqEquipments.Include(m => m.EquipIdDeptNavigation).Include(m => m.EquipIdUserNavigation).Include(m => m.EquipSupplierNavigation).Include(m => m.EquipTypeNavigation);
            //return View(await xtMngEuipmentContext.ToListAsync());
            var result = await _context.MngEqEquipments
               .FromSqlRaw("Exec spSearch @ctr='equipment', @act='list'")
               .ToListAsync();

            return View(result);
        }

        // GET: Equipment/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqEquipment = await _context.MngEqEquipments
                .Include(m => m.EquipIdDeptNavigation)
                .Include(m => m.EquipIdUserNavigation)
                .Include(m => m.EquipSupplierNavigation)
                .Include(m => m.EquipTypeNavigation)
                .FirstOrDefaultAsync(m => m.EquipId == id);
            if (mngEqEquipment == null)
            {
                return NotFound();
            }

            return View(mngEqEquipment);
        }

        // GET: Equipment/Create
        public IActionResult Create()
        {
            ViewData["EquipIdDept"] = new SelectList(_context.BoPhans, "MaPb", "MaPb");
            ViewData["EquipIdUser"] = new SelectList(_context.NhanViens, "MaNv", "MaNv");
            ViewData["EquipSupplier"] = new SelectList(_context.MngEqSuppliers, "SupId", "SupId");
            ViewData["EquipType"] = new SelectList(_context.MngEqEquipmentTypes, "EqTypeId", "EqTypeId");
            return View();
        }

        // POST: Equipment/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EquipId,EquipIdDept,EquipSupplier,EquipIdUser,EquipName,EquipType,EquipPurchaseDate,EquipWarrantyEndDate,EquipStatus,EquipOriginalCost,EquipUsefulTime,EquipResidualVal,EquipQrCode")] MngEqEquipment mngEqEquipment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mngEqEquipment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EquipIdDept"] = new SelectList(_context.BoPhans, "MaPb", "MaPb", mngEqEquipment.EquipIdDept);
            ViewData["EquipIdUser"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqEquipment.EquipIdUser);
            ViewData["EquipSupplier"] = new SelectList(_context.MngEqSuppliers, "SupId", "SupId", mngEqEquipment.EquipSupplier);
            ViewData["EquipType"] = new SelectList(_context.MngEqEquipmentTypes, "EqTypeId", "EqTypeId", mngEqEquipment.EquipType);
          
            return View(mngEqEquipment);
        }

        // GET: Equipment/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqEquipment = await _context.MngEqEquipments.FindAsync(id);
            if (mngEqEquipment == null)
            {
                return NotFound();
            }
            ViewData["EquipIdDept"] = new SelectList(_context.BoPhans, "MaPb", "MaPb", mngEqEquipment.EquipIdDept);
            ViewData["EquipIdUser"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqEquipment.EquipIdUser);
            ViewData["EquipSupplier"] = new SelectList(_context.MngEqSuppliers, "SupId", "SupId", mngEqEquipment.EquipSupplier);
            ViewData["EquipType"] = new SelectList(_context.MngEqEquipmentTypes, "EqTypeId", "EqTypeId", mngEqEquipment.EquipType);
            return View(mngEqEquipment);
        }

        // POST: Equipment/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EquipId,EquipIdDept,EquipSupplier,EquipIdUser,EquipName,EquipType,EquipPurchaseDate,EquipWarrantyEndDate,EquipStatus,EquipOriginalCost,EquipUsefulTime,EquipResidualVal,EquipQrCode")] MngEqEquipment mngEqEquipment)
        {
            if (id != mngEqEquipment.EquipId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mngEqEquipment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MngEqEquipmentExists(mngEqEquipment.EquipId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EquipIdDept"] = new SelectList(_context.BoPhans, "MaPb", "MaPb", mngEqEquipment.EquipIdDept);
            ViewData["EquipIdUser"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqEquipment.EquipIdUser);
            ViewData["EquipSupplier"] = new SelectList(_context.MngEqSuppliers, "SupId", "SupId", mngEqEquipment.EquipSupplier);
            ViewData["EquipType"] = new SelectList(_context.MngEqEquipmentTypes, "EqTypeId", "EqTypeId", mngEqEquipment.EquipType);
            return View(mngEqEquipment);
        }

        // GET: Equipment/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqEquipment = await _context.MngEqEquipments
                .Include(m => m.EquipIdDeptNavigation)
                .Include(m => m.EquipIdUserNavigation)
                .Include(m => m.EquipSupplierNavigation)
                .Include(m => m.EquipTypeNavigation)
                .FirstOrDefaultAsync(m => m.EquipId == id);
            if (mngEqEquipment == null)
            {
                return NotFound();
            }

            return View(mngEqEquipment);
        }

        // POST: Equipment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mngEqEquipment = await _context.MngEqEquipments.FindAsync(id);
            if (mngEqEquipment != null)
            {
                _context.MngEqEquipments.Remove(mngEqEquipment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MngEqEquipmentExists(int id)
        {
            return _context.MngEqEquipments.Any(e => e.EquipId == id);
        }
        public async Task<IActionResult> SearchEquipment(string strName, string strRole, string strStatus)
        {
            var result = await _context.UserVm
            .FromSqlInterpolated($@"EXEC spSearch 
                @ctr={"account"}, 
                @act={"search"}, 
                @name={strName}, 
                @role={strRole}, 
                @status={strStatus}")
            .ToListAsync();

            return View("Index", result);
        }
    }
}
