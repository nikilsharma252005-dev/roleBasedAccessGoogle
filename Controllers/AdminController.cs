using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using roleBasedAccessGoogle.Models;
using System.Linq;
using System.Collections.Generic;

namespace roleBasedAccessGoogle.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // ==================== Admin Home ====================
        public IActionResult AdminHome()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var isAdmin = HttpContext.Session.GetString("IsAdmin");

            if (!userId.HasValue || isAdmin != "True")
                return RedirectToAction("Login", "Account");

            return View("~/Views/Admin/AdminHome.cshtml");
        }

        // ==================== Create Dashboard ====================
        [HttpGet]
        public IActionResult CreateDashboard() => View();

        [HttpPost]
        public IActionResult CreateDashboard(Dashboard model)
        {
            if (ModelState.IsValid)
            {
                if (_context.Dashboards.Any(d => d.DashboardName.ToLower() == model.DashboardName.ToLower()))
                {
                    ViewBag.Error = "Dashboard name already exists!";
                    return View(model);
                }

                _context.Dashboards.Add(model);
                _context.SaveChanges();
                ViewBag.Success = "Dashboard created successfully!";
                ModelState.Clear();
                return View();
            }
            return View(model);
        }

        // ==================== Create User ====================
        [HttpGet]
        public IActionResult CreateUser() => View();

        [HttpPost]
        public IActionResult CreateUser(string username, string password, bool isAdmin = false)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Username and password are required.";
                return View();
            }

            if (_context.Users.Any(u => u.Username.ToLower() == username.ToLower()))
            {
                ViewBag.Error = "Username already exists.";
                return View();
            }

            _context.Users.Add(new User
            {
                Username = username,
                PasswordHash = password,
                IsAdmin = isAdmin
            });

            _context.SaveChanges();
            ViewBag.Success = "User created successfully!";
            ModelState.Clear();
            return View();
        }

        // ==================== Assign Permissions ====================
        [HttpGet]
        public IActionResult AssignPermissions()
        {
            var model = new AssignPermissionsViewModel
            {
                Users = _context.Users.ToList(),
                Dashboards = _context.Dashboards.ToList(),
                SelectedDashboardIds = new List<int>()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult AssignPermissions(AssignPermissionsViewModel model)
        {
            if (model.SelectedUserId == 0)
            {
                ModelState.AddModelError("", "Please select a user.");
                model.Users = _context.Users.ToList();
                model.Dashboards = _context.Dashboards.ToList();
                return View(model);
            }

            var oldPermissions = _context.UserDashboardPermissions.Where(p => p.UserId == model.SelectedUserId);
            _context.UserDashboardPermissions.RemoveRange(oldPermissions);

            if (model.SelectedDashboardIds != null)
            {
                foreach (var dashId in model.SelectedDashboardIds)
                {
                    _context.UserDashboardPermissions.Add(new UserDashboardPermission
                    {
                        UserId = model.SelectedUserId,
                        DashboardId = dashId
                    });
                }
            }

            _context.SaveChanges();
            ViewBag.Success = "Permissions updated successfully!";
            model.Users = _context.Users.ToList();
            model.Dashboards = _context.Dashboards.ToList();
            return View(model);
        }

        // ==================== Manage Dashboards ====================
        [HttpGet]
        public IActionResult ManageDashboards()
        {
            var dashboards = _context.Dashboards.ToList();
            return View(dashboards);
        }

        [HttpPost]
        public IActionResult UpdateDashboard([FromBody] Dashboard model)
        {
            if (model == null) return Json(new { success = false, message = "Invalid request!" });

            var dash = _context.Dashboards.FirstOrDefault(d => d.Id == model.Id);
            if (dash == null) return Json(new { success = false, message = "Dashboard not found!" });

            if (_context.Dashboards.Any(d => d.DashboardName.ToLower() == model.DashboardName.ToLower() && d.Id != model.Id))
                return Json(new { success = false, message = "Dashboard name already exists!" });

            dash.DashboardName = model.DashboardName;
            dash.DashboardUrl = model.DashboardUrl;
            _context.SaveChanges();

            return Json(new { success = true, message = "Dashboard updated successfully!" });
        }

        [HttpPost]
        public IActionResult DeleteDashboard([FromBody] Dashboard model)
        {
            if (model == null) return Json(new { success = false, message = "Invalid request!" });

            var dash = _context.Dashboards.FirstOrDefault(d => d.Id == model.Id);
            if (dash == null) return Json(new { success = false, message = "Dashboard not found!" });

            // Remove associated user permissions
            var permissions = _context.UserDashboardPermissions.Where(p => p.DashboardId == dash.Id);
            _context.UserDashboardPermissions.RemoveRange(permissions);

            _context.Dashboards.Remove(dash);
            _context.SaveChanges();

            return Json(new { success = true, message = "Dashboard deleted successfully!" });
        }
    }
}
