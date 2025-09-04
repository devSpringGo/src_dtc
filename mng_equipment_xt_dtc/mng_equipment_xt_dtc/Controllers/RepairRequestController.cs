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
    public class RepairRequestController : Controller
    {
        private readonly XtMngEuipmentContext _context;

        public RepairRequestController(XtMngEuipmentContext context)
        {
            _context = context;
        }

        // GET: RepairRequest
        public async Task<IActionResult> Index()
        {
            var xtMngEuipmentContext = _context.MngEqRepairRequests.Include(m => m.ReqIdEquipNavigation).Include(m => m.ReqIdUserNavigation).Include(m => m.ReqSupplierNavigation);
            return View(await xtMngEuipmentContext.ToListAsync());
        }

        // GET: RepairRequest/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqRepairRequest = await _context.MngEqRepairRequests
                .Include(m => m.ReqIdEquipNavigation)
                .Include(m => m.ReqIdUserNavigation)
                .Include(m => m.ReqSupplierNavigation)
                .FirstOrDefaultAsync(m => m.ReqId == id);
            if (mngEqRepairRequest == null)
            {
                return NotFound();
            }

            return View(mngEqRepairRequest);
        }

        // GET: RepairRequest/Create
        public IActionResult Create()
        {
            ViewData["ReqIdEquip"] = new SelectList(_context.MngEqEquipments, "EquipId", "EquipId");
            ViewData["ReqIdUser"] = new SelectList(_context.NhanViens, "MaNv", "MaNv");
            ViewData["ReqSupplier"] = new SelectList(_context.MngEqSuppliers, "SupId", "SupId");
            return View();
        }

        // POST: RepairRequest/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReqId,ReqIdEquip,ReqIdUser,ReqDate,ReqUrgencyLevel,ReqDescription,ReqImgPath,ReqSupplier,ReqStatus")] MngEqRepairRequest mngEqRepairRequest)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mngEqRepairRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReqIdEquip"] = new SelectList(_context.MngEqEquipments, "EquipId", "EquipId", mngEqRepairRequest.ReqIdEquip);
            ViewData["ReqIdUser"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqRepairRequest.ReqIdUser);
            ViewData["ReqSupplier"] = new SelectList(_context.MngEqSuppliers, "SupId", "SupId", mngEqRepairRequest.ReqSupplier);
            return View(mngEqRepairRequest);
        }

        // GET: RepairRequest/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqRepairRequest = await _context.MngEqRepairRequests.FindAsync(id);
            if (mngEqRepairRequest == null)
            {
                return NotFound();
            }
            ViewData["ReqIdEquip"] = new SelectList(_context.MngEqEquipments, "EquipId", "EquipId", mngEqRepairRequest.ReqIdEquip);
            ViewData["ReqIdUser"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqRepairRequest.ReqIdUser);
            ViewData["ReqSupplier"] = new SelectList(_context.MngEqSuppliers, "SupId", "SupId", mngEqRepairRequest.ReqSupplier);
            return View(mngEqRepairRequest);
        }

        // POST: RepairRequest/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReqId,ReqIdEquip,ReqIdUser,ReqDate,ReqUrgencyLevel,ReqDescription,ReqImgPath,ReqSupplier,ReqStatus")] MngEqRepairRequest mngEqRepairRequest)
        {
            if (id != mngEqRepairRequest.ReqId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mngEqRepairRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MngEqRepairRequestExists(mngEqRepairRequest.ReqId))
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
            ViewData["ReqIdEquip"] = new SelectList(_context.MngEqEquipments, "EquipId", "EquipId", mngEqRepairRequest.ReqIdEquip);
            ViewData["ReqIdUser"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqRepairRequest.ReqIdUser);
            ViewData["ReqSupplier"] = new SelectList(_context.MngEqSuppliers, "SupId", "SupId", mngEqRepairRequest.ReqSupplier);
            return View(mngEqRepairRequest);
        }

        // GET: RepairRequest/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqRepairRequest = await _context.MngEqRepairRequests
                .Include(m => m.ReqIdEquipNavigation)
                .Include(m => m.ReqIdUserNavigation)
                .Include(m => m.ReqSupplierNavigation)
                .FirstOrDefaultAsync(m => m.ReqId == id);
            if (mngEqRepairRequest == null)
            {
                return NotFound();
            }

            return View(mngEqRepairRequest);
        }

        // POST: RepairRequest/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mngEqRepairRequest = await _context.MngEqRepairRequests.FindAsync(id);
            if (mngEqRepairRequest != null)
            {
                _context.MngEqRepairRequests.Remove(mngEqRepairRequest);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MngEqRepairRequestExists(int id)
        {
            return _context.MngEqRepairRequests.Any(e => e.ReqId == id);
        }
    }
}
