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
    public class NhanVienController : Controller
    {
        private readonly XtMngEuipmentContext _context;

        public NhanVienController(XtMngEuipmentContext context)
        {
            _context = context;
        }

        // GET: NhanVien
        public async Task<IActionResult> Index()
        {
            var xtMngEuipmentContext = _context.NhanViens.Include(n => n.MaPbNavigation).Include(n => n.UsrRoleNavigation);
            return View(await xtMngEuipmentContext.ToListAsync());
        }

        // GET: NhanVien/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanVien = await _context.NhanViens
                .Include(n => n.MaPbNavigation)
                .Include(n => n.UsrRoleNavigation)
                .FirstOrDefaultAsync(m => m.MaNv == id);
            if (nhanVien == null)
            {
                return NotFound();
            }

            return View(nhanVien);
        }

        // GET: NhanVien/Create
        public IActionResult Create()
        {
            ViewData["MaPb"] = new SelectList(_context.BoPhans, "MaPb", "MaPb");
            ViewData["UsrRole"] = new SelectList(_context.MngEqRoles, "RoleId", "RoleId");
            return View();
        }

        // POST: NhanVien/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaNv,MaPb,HoVaTen,TenKhongDau,SoCmnd,NgaySinh,DienThoai,DiaChi,Email,MaChucVu,ChucVu,TonDau,NgayNghiCb,NgayDauLamViec,Gio,GhiChu,Act,QuanHe,HeSo,GioiTinh,NgayKetThuc,NgayVaoCongTy,NgayHetHd,BiDanh,Tmp,QuanLyGt,DongPhuc,NgayNhanDp,ThoiHanDp,NgayNghiViec,EditTf,NotKpis,NgayCapNhat,MaCc,MaPbDc,NgayDc,MaTinhLuong,AddBkr,StDuyetMaNv,StDuyetMaPb,StNhomMaNv,StNhomMaPb,MaBluong,TenUserSd,LockKpis,SoTt5phutNv,TapTinCv,DuyetHs,TrinhDo,ChoOhienTai,NgayBoNhiem,UsrRole")] NhanVien nhanVien)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nhanVien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaPb"] = new SelectList(_context.BoPhans, "MaPb", "MaPb", nhanVien.MaPb);
            ViewData["UsrRole"] = new SelectList(_context.MngEqRoles, "RoleId", "RoleId", nhanVien.UsrRole);
            return View(nhanVien);
        }

        // GET: NhanVien/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var userId = HttpContext.Session.GetString("ssUser");
            ViewBag.UserId = userId;

            if (id == null)
            {
                return NotFound();
            }

            var nhanVien = await _context.NhanViens.FindAsync(id);
            if (nhanVien == null)
            {
                return NotFound();
            }
            ViewData["MaPb"] = new SelectList(_context.BoPhans, "MaPb", "MaPb", nhanVien.MaPb);
            ViewData["UsrRole"] = new SelectList(_context.MngEqRoles, "RoleId", "RoleId", nhanVien.UsrRole);
            return View(nhanVien);
        }

        // POST: NhanVien/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,MaNv,MaPb,HoVaTen,TenKhongDau,SoCmnd,NgaySinh,DienThoai,DiaChi,Email,MaChucVu,ChucVu,TonDau,NgayNghiCb,NgayDauLamViec,Gio,GhiChu,Act,QuanHe,HeSo,GioiTinh,NgayKetThuc,NgayVaoCongTy,NgayHetHd,BiDanh,Tmp,QuanLyGt,DongPhuc,NgayNhanDp,ThoiHanDp,NgayNghiViec,EditTf,NotKpis,NgayCapNhat,MaCc,MaPbDc,NgayDc,MaTinhLuong,AddBkr,StDuyetMaNv,StDuyetMaPb,StNhomMaNv,StNhomMaPb,MaBluong,TenUserSd,LockKpis,SoTt5phutNv,TapTinCv,DuyetHs,TrinhDo,ChoOhienTai,NgayBoNhiem,UsrRole")] NhanVien nhanVien)
        {
            if (id != nhanVien.MaNv)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nhanVien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NhanVienExists(nhanVien.MaNv))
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
            ViewData["MaPb"] = new SelectList(_context.BoPhans, "MaPb", "MaPb", nhanVien.MaPb);
            ViewData["UsrRole"] = new SelectList(_context.MngEqRoles, "RoleId", "RoleId", nhanVien.UsrRole);
            return View(nhanVien);
        }

        // GET: NhanVien/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanVien = await _context.NhanViens
                .Include(n => n.MaPbNavigation)
                .Include(n => n.UsrRoleNavigation)
                .FirstOrDefaultAsync(m => m.MaNv == id);
            if (nhanVien == null)
            {
                return NotFound();
            }

            return View(nhanVien);
        }

        // POST: NhanVien/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var nhanVien = await _context.NhanViens.FindAsync(id);
            if (nhanVien != null)
            {
                _context.NhanViens.Remove(nhanVien);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NhanVienExists(string id)
        {
            return _context.NhanViens.Any(e => e.MaNv == id);
        }
    }
}
