using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using mng_equipment_xt_dtc.Models;
using mng_equipment_xt_dtc.Models.Entities;
using mng_equipment_xt_dtc.Models.ViewModels.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Threading.Tasks;

namespace mng_equipment_xt_dtc.Controllers
{
    public class AccountController : Controller
    {
        private readonly XtMngEuipmentContext _context;

        public AccountController(XtMngEuipmentContext context)
        {
            _context = context;
        }

        //show list account
        public async Task<IActionResult> Index()
        {
            //set active side bar
            if(ViewBag.Active == null)
            {
                ViewBag.Active = "account";
            }

            //check if signed then allow show admin else back to login
            //get ssUser from login
            var password = HttpContext.Session.GetString("ssPassword");
            if (password != null)
            {
                //test
            }
            var user = HttpContext.Session.GetString("ssUser");
            ViewBag.UserId = user;
            if (user == null) {
                return RedirectToAction("Login", "Account");
            }
            else
            {
                TempData["tdRole"] = HttpContext.Session.GetString("ssRole");

                var result = await _context.UserVm
                .FromSqlRaw("select * from dbo.vwGetAllUser")
                .ToListAsync();


               /// var result = await query.ToListAsync();

                return View(result);
            }       
        }

        public IActionResult Login()
        {
            var saveUsername = HttpContext.Session.GetString("ssUsername");
            var savePassword = HttpContext.Session.GetString("ssPassword");
            //Check if have password and username saved then set item in view
            if (!string.IsNullOrEmpty(saveUsername) && !string.IsNullOrEmpty(savePassword)) {
                ViewBag.Checked = true;
                ViewBag.svUsername = saveUsername;
                ViewBag.svPassword = savePassword;
            }
            return View();
        }
        //login => check role to show category user can use
        //=> admin: full
        //=> manage: some category for manage
        //=> staff: category of staff
        //post
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, bool remember)
        {
            //check null input 
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            //get info user
            var user = await _context.QuyenSds.FirstOrDefaultAsync(u => u.MaNv == username && u.Password == password);
            if (user != null)
            {
                if (user.Password == password)
                {
                    if (remember)
                    {
                        HttpContext.Session.SetString("ssPassword", password);
                    }
                    else
                    {
                        HttpContext.Session.Remove("ssPassword");
                    }
                    // save session
                    HttpContext.Session.SetString("ssUser", username);
                    // get role user to show category func
                    var roleId = await _context.NhanViens
                    .Where(a => a.MaNv == username)
                    .Select(a => a.UsrRole)
                    .FirstOrDefaultAsync();

                    //if role admin then full action, manage have role less more, staff basic role
                    if (roleId != null)
                    {
                        HttpContext.Session.SetString("ssRoleId", roleId?.ToString() ?? string.Empty);                        
                    }
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["Error"] = "Vui lòng kiểm tra lại mật khẩu.";
                }

            }
            TempData["Error"] = "Vui lòng kiểm tra lại thông tin.";
            return View();
        }
        // GET: Account/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quyenSd = await _context.QuyenSds.FindAsync(id);
            if (quyenSd == null)
            {
                return NotFound();
            }
            ViewData["MaNv"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", quyenSd.MaNv);
            ViewData["MaPb"] = new SelectList(_context.BoPhans, "MaPb", "MaPb", quyenSd.MaPb);
            return View(quyenSd);
        }

        // POST: Account/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("IdUser,TenUser,MaNv,MaPb,Password,PhanQuyen,TruyCap,GhiChu,LoaiPm,QuyenTruyCap,PhanNhomQl,DuocPhep,Idud,TaiLieuUser,ShareFile,StDayOff,ChiNhanh,SendPassWord,SendUserName,SmtpServerPort,SmtpServer,QuyenTruyCapWeb,SmtpDeadline,UyQuyen,AutSale,PathDataFile,PathImg,IdMay,TapTinCc,KeyDoticom,LuuTru,FontSys,PhanQuyenPos,FontMenu,LockCong,Status")] QuyenSd quyenSd)
        {
            if (id != quyenSd.TenUser)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(quyenSd);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QuyenSdExists(quyenSd.TenUser))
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
            ViewData["MaNv"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", quyenSd.MaNv);
            ViewData["MaPb"] = new SelectList(_context.BoPhans, "MaPb", "MaPb", quyenSd.MaPb);
            return View(quyenSd);
        }

        //action search start
        [HttpGet]
        public async Task<IActionResult> SearchAccount(string strName, string strRole, string strStatus)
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
        //action search end

        private bool QuyenSdExists(string input)
        {
            return _context.QuyenSds.Any(e => e.TenUser == input);
        }
    }
}
