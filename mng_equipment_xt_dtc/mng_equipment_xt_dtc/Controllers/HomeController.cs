using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using mng_equipment_xt_dtc.Models;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace mng_equipment_xt_dtc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly XtMngEuipmentContext _context;

        public HomeController(ILogger<HomeController> logger, XtMngEuipmentContext context)
        {
            _logger = logger;
            _context = context;
        }

        //if login success then go to admin, set role belong to Temdata[userRole] from login
        //=> 1.admin can see full rol: report, manage (account, user, staff, request,...)
        //2.Manage
        //=> 2.1/manage store or dept: create request(self-req, req of branch), info staff of branch, report of branch
        //=> 2.2/manage technical: see full request,repair history of equipment, kpi of staff in dept technical 
        //3.Staff: create request, see equipment they own
        //-------------------------------------
        //index of admin:
        //1.Show report => viewModel Report
        //2.func
        ////2.1. List account
        ////2.2. List role
        ////2.2. List user
        ////2.3. Type of equipment
        ////2.4. list equipment
        ////2.5. supplier
        ////2.6. request repair equipment
        ////2.6. repair history
        ////2.7. Department
        ////2.8. Usage history
        ////2.9. Tranfer equipment
        ////2.10. liqdation
        ////2.11. repair sparepart
        //--------------------------------
        //public IActionResult Index()
        //{
        //    ////get ss user to check log in
        //    var isLogin = HttpContext.Session.GetString("ssUser");
        //    if (isLogin != null)
        //    {
        //        TempData["tdRole"] = HttpContext.Session.GetString("ssRole");
        //        var userIdParam = new SqlParameter("@UserId", isLogin);

        //        var infoUser = _context.UserVm
        //        .FromSqlRaw("EXEC GetInfoAccount @UserId", userIdParam)
        //        .FirstOrDefaultAsync();

        //        return View(infoUser);

        //    }
        //    else
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //}
        public async Task<IActionResult> Index()
        {
            //set active side bar
            if (ViewBag.Active == null)
            {
                ViewBag.Active = "home";
            }
            //Check user is login Y/N
            var userId = HttpContext.Session.GetString("ssUser");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            //Get info show
            var roleInfo = await (from nv in _context.NhanViens
                                  join r in _context.MngEqRoles on nv.UsrRole equals r.RoleId
                                  where nv.MaNv == userId
                                  select new
                                  {
                                      Fullname = nv.HoVaTen,
                                      RoleId = nv.UsrRole,
                                      RoleName = r.RoleName
                                  })
             .FirstOrDefaultAsync();
            //Show info
            ViewBag.Role = roleInfo?.RoleName ?? string.Empty;
            ViewBag.FullName = roleInfo?.Fullname;
            TempData["tdRole"] = HttpContext.Session.GetString("ssRole");

            //Get data user
            var userIdParam = new SqlParameter("@UserId", userId);
            var result = await _context.UserVm
                .FromSqlRaw("EXEC GetInfoAccount @UserId", userIdParam)
                .ToListAsync();

            var infoUser = result.FirstOrDefault();

            return View(infoUser);
        }



        [HttpPost]
        public IActionResult Logout()
        {
            //if click remember password
            var password = HttpContext.Session.GetString("ssPassword");
            if (password != null)
            {
                HttpContext.Session.SetString("ssUsername", HttpContext.Session.GetString("ssUser"));
            }
            //clear all ss
            //HttpContext.Session.Clear();
            HttpContext.Session.Remove("ssUser");
            return RedirectToAction("Login", "Account");
        }
    }
}
