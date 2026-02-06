using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using roleBasedAccessGoogle.Models;
using System.Linq;

namespace roleBasedAccessGoogle.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var isAdmin = HttpContext.Session.GetString("IsAdmin");

            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            // ✅ If admin, show dashboard management page
            if (isAdmin == "True")
            {
                var dashboards = _context.Dashboards.ToList();
                return View("~/Views/Dashboard/Index.cshtml", dashboards);
            }

            // ✅ If normal user, show only permitted dashboards
            int uid = userId.Value;
            var permittedDashboards = _context.UserDashboardPermissions
                .Where(p => p.UserId == uid)
                .Include(p => p.Dashboard)
                .Select(p => p.Dashboard)
                .ToList();

            return View("~/Views/Dashboard/Index.cshtml", permittedDashboards);
        }

        [HttpPost]
        public IActionResult CreateDashboard(string dashboardName, string dashboardUrl)
        {
            if (string.IsNullOrWhiteSpace(dashboardName) || string.IsNullOrWhiteSpace(dashboardUrl))
            {
                TempData["Error"] = "Name and URL are required.";
                return RedirectToAction("Index");
            }

            // ✅ Prevent duplicate dashboard names
            if (_context.Dashboards.Any(d => d.DashboardName == dashboardName))
            {
                TempData["Error"] = "A dashboard with this name already exists.";
                return RedirectToAction("Index");
            }

            var newDashboard = new Dashboard
            {
                DashboardName = dashboardName,
                DashboardUrl = dashboardUrl
            };

            _context.Dashboards.Add(newDashboard);
            _context.SaveChanges();
            TempData["Success"] = "Dashboard created successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult EditDashboard(int id, string dashboardName, string dashboardUrl)
        {
            var dashboard = _context.Dashboards.FirstOrDefault(d => d.Id == id);
            if (dashboard == null)
            {
                TempData["Error"] = "Dashboard not found.";
                return RedirectToAction("Index");
            }

            // ✅ Prevent duplicate names for other dashboards
            if (_context.Dashboards.Any(d => d.DashboardName == dashboardName && d.Id != id))
            {
                TempData["Error"] = "A dashboard with this name already exists.";
                return RedirectToAction("Index");
            }

            dashboard.DashboardName = dashboardName;
            dashboard.DashboardUrl = dashboardUrl;
            _context.SaveChanges();

            TempData["Success"] = "Dashboard updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteDashboard(int id)
        {
            var dashboard = _context.Dashboards.FirstOrDefault(d => d.Id == id);
            if (dashboard == null)
            {
                TempData["Error"] = "Dashboard not found.";
                return RedirectToAction("Index");
            }

            // Remove related permissions first to avoid foreign key constraint issues
            var relatedPermissions = _context.UserDashboardPermissions
                .Where(p => p.DashboardId == id);
            _context.UserDashboardPermissions.RemoveRange(relatedPermissions);

            _context.Dashboards.Remove(dashboard);
            _context.SaveChanges();

            TempData["Success"] = "Dashboard deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
