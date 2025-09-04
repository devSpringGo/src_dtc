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
    public class RepairHistoryController : Controller
    {
        private readonly XtMngEuipmentContext _context;

        public RepairHistoryController(XtMngEuipmentContext context)
        {
            _context = context;
        }

        // GET: RepairHistory
        public async Task<IActionResult> Index()
        {
            var xtMngEuipmentContext = _context.MngEqRepairHistories.Include(m => m.RhIdEquipNavigation).Include(m => m.RhIdReqNavigation).Include(m => m.RhIdTechnicalNavigation);
            return View(await xtMngEuipmentContext.ToListAsync());
        }

        // GET: RepairHistory/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqRepairHistory = await _context.MngEqRepairHistories
                .Include(m => m.RhIdEquipNavigation)
                .Include(m => m.RhIdReqNavigation)
                .Include(m => m.RhIdTechnicalNavigation)
                .FirstOrDefaultAsync(m => m.RhId == id);
            if (mngEqRepairHistory == null)
            {
                return NotFound();
            }

            return View(mngEqRepairHistory);
        }

        // GET: RepairHistory/Create
        public IActionResult Create()
        {
            ViewData["RhIdEquip"] = new SelectList(_context.MngEqEquipments, "EquipId", "EquipId");
            ViewData["RhIdReq"] = new SelectList(_context.MngEqRepairRequests, "ReqId", "ReqId");
            ViewData["RhIdTechnical"] = new SelectList(_context.NhanViens, "MaNv", "MaNv");
            return View();
        }

        // POST: RepairHistory/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RhId,RhIdEquip,RhIdTechnical,RhIdReq,RhCreatedDate,RhEstimateDate,RhRepairDate,RhDescription,RhCost,RhTypeRepair,RhApproveBy,RhStatus")] MngEqRepairHistory mngEqRepairHistory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mngEqRepairHistory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RhIdEquip"] = new SelectList(_context.MngEqEquipments, "EquipId", "EquipId", mngEqRepairHistory.RhIdEquip);
            ViewData["RhIdReq"] = new SelectList(_context.MngEqRepairRequests, "ReqId", "ReqId", mngEqRepairHistory.RhIdReq);
            ViewData["RhIdTechnical"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqRepairHistory.RhIdTechnical);
            return View(mngEqRepairHistory);
        }

        // GET: RepairHistory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqRepairHistory = await _context.MngEqRepairHistories.FindAsync(id);
            if (mngEqRepairHistory == null)
            {
                return NotFound();
            }
            ViewData["RhIdEquip"] = new SelectList(_context.MngEqEquipments, "EquipId", "EquipId", mngEqRepairHistory.RhIdEquip);
            ViewData["RhIdReq"] = new SelectList(_context.MngEqRepairRequests, "ReqId", "ReqId", mngEqRepairHistory.RhIdReq);
            ViewData["RhIdTechnical"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqRepairHistory.RhIdTechnical);
            return View(mngEqRepairHistory);
        }

        // POST: RepairHistory/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RhId,RhIdEquip,RhIdTechnical,RhIdReq,RhCreatedDate,RhEstimateDate,RhRepairDate,RhDescription,RhCost,RhTypeRepair,RhApproveBy,RhStatus")] MngEqRepairHistory mngEqRepairHistory)
        {
            if (id != mngEqRepairHistory.RhId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mngEqRepairHistory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MngEqRepairHistoryExists(mngEqRepairHistory.RhId))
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
            ViewData["RhIdEquip"] = new SelectList(_context.MngEqEquipments, "EquipId", "EquipId", mngEqRepairHistory.RhIdEquip);
            ViewData["RhIdReq"] = new SelectList(_context.MngEqRepairRequests, "ReqId", "ReqId", mngEqRepairHistory.RhIdReq);
            ViewData["RhIdTechnical"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", mngEqRepairHistory.RhIdTechnical);
            return View(mngEqRepairHistory);
        }

        // GET: RepairHistory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mngEqRepairHistory = await _context.MngEqRepairHistories
                .Include(m => m.RhIdEquipNavigation)
                .Include(m => m.RhIdReqNavigation)
                .Include(m => m.RhIdTechnicalNavigation)
                .FirstOrDefaultAsync(m => m.RhId == id);
            if (mngEqRepairHistory == null)
            {
                return NotFound();
            }

            return View(mngEqRepairHistory);
        }

        // POST: RepairHistory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mngEqRepairHistory = await _context.MngEqRepairHistories.FindAsync(id);
            if (mngEqRepairHistory != null)
            {
                _context.MngEqRepairHistories.Remove(mngEqRepairHistory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MngEqRepairHistoryExists(int id)
        {
            return _context.MngEqRepairHistories.Any(e => e.RhId == id);
        }
    }
}
