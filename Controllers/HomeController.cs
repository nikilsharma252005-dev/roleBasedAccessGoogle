using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using roleBasedAccessGoogle.Models;
using System.Linq;

namespace roleBasedAccessGoogle.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            int uid = userId.Value;

            var permittedDashboards = _context.UserDashboardPermissions
                .Where(p => p.UserId == uid)
                .Include(p => p.Dashboard)
                .Select(p => p.Dashboard)
                .ToList();

            ViewBag.Permitted = permittedDashboards;
            ViewBag.AllDashboards = _context.Dashboards.ToList();

            return View("~/Views/Dashboard/Index.cshtml");
        }
    }
}
