using System;
using System.Linq;
using System.Web.Mvc;
using autobase.Data;
using autobase.Helpers;
using autobase.Models;
using autobase.Models.DTOs;

namespace autobase.Controllers
{
    public class UserController : Controller
    {
        private readonly AutobaseDbContext _db = new AutobaseDbContext();

        // ── Helpers ──────────────────────────────────────────────────────────

        /// <summary>True when an Admin or SuperAdmin is logged in via session.</summary>
        private bool IsAdminLoggedIn()
        {
            var role = Session["Role"]?.ToString();
            return Session["EmployeeId"] != null
                   && (role == "Admin" || role == "SuperAdmin");
        }

        /// <summary>Feeds the sidebar/topbar with the logged-in user's info.</summary>
        private void SetViewBag()
        {
            ViewBag.EmployeeName = Session["EmployeeName"]?.ToString();
            ViewBag.Role = Session["Role"]?.ToString();
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: /User/AddUser
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet]
        public ActionResult AddUser()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Account");

            SetViewBag();
            return View(new AddUserDto());
        }

        // ─────────────────────────────────────────────────────────────────────
        // POST: /User/AddUser  →  saves new employee to the database
        // ─────────────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddUser(AddUserDto dto)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Account");

            // Only SuperAdmin can create another Admin or SuperAdmin account
            var currentRole = Session["Role"]?.ToString();
            if ((dto.Role == "Admin" || dto.Role == "SuperAdmin") && currentRole != "SuperAdmin")
            {
                ModelState.AddModelError("Role", "Only SuperAdmin can assign the Admin role.");
            }

            // Duplicate employee number check
            if (_db.Employees.Any(e => e.EmployeeNumber == dto.EmployeeNumber))
            {
                ModelState.AddModelError("EmployeeNumber",
                    "This employee number is already registered.");
            }

            // Return form with errors if validation failed
            if (!ModelState.IsValid)
            {
                SetViewBag();
                return View(dto);
            }

            // Map DTO → Employee entity and save
            var employee = new Employee
            {
                FullName = dto.FullName,
                EmployeeNumber = dto.EmployeeNumber,
                MobileNumber = dto.MobileNumber,
                Designation = dto.Designation,
                Department = dto.Department,
                Role = dto.Role,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _db.Employees.Add(employee);
            _db.SaveChanges();

            TempData["Success"] = $"User '{dto.FullName}' created successfully! They can now login.";
            return RedirectToAction("AddUser");
        }
        // ── GET: /User/EditUser  →  shows the user list ──────────────────────────
        [HttpGet]
        public ActionResult EditUser()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Account");

            SetViewBag();
            var users = _db.Employees.OrderBy(e => e.FullName).ToList();
            return View(users);
        }

        // ── GET: /User/EditUserForm/5  →  loads one user into the edit form ──────
        [HttpGet]
        public ActionResult EditUserForm(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Account");

            var emp = _db.Employees.Find(id);
            if (emp == null)
                return HttpNotFound();

            SetViewBag();

            var dto = new EditUserDto
            {
                Id = emp.Id,
                FullName = emp.FullName,
                EmployeeNumber = emp.EmployeeNumber,
                MobileNumber = emp.MobileNumber,
                Designation = emp.Designation,
                Department = emp.Department,
                Role = emp.Role,
                IsActive = emp.IsActive
            };

            return View(dto);
        }

        // ── POST: /User/EditUserForm  →  saves changes ────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditUserForm(EditUserDto dto)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Account");

            var currentRole = Session["Role"]?.ToString();

            // Only SuperAdmin can assign Admin/SuperAdmin roles
            if ((dto.Role == "Admin" || dto.Role == "SuperAdmin") && currentRole != "SuperAdmin")
                ModelState.AddModelError("Role", "Only SuperAdmin can assign the Admin role.");

            // Duplicate employee number check (exclude self)
            if (_db.Employees.Any(e => e.EmployeeNumber == dto.EmployeeNumber && e.Id != dto.Id))
                ModelState.AddModelError("EmployeeNumber", "This employee number is already used.");

            if (!ModelState.IsValid)
            {
                SetViewBag();
                return View(dto);
            }

            var emp = _db.Employees.Find(dto.Id);
            if (emp == null) return HttpNotFound();

            emp.FullName = dto.FullName;
            emp.EmployeeNumber = dto.EmployeeNumber;
            emp.MobileNumber = dto.MobileNumber;
            emp.Designation = dto.Designation;
            emp.Department = dto.Department;
            emp.Role = dto.Role;
            emp.IsActive = dto.IsActive;

            // Only update password if a new one was provided
            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
                emp.PasswordHash = PasswordHelper.HashPassword(dto.NewPassword);

            _db.SaveChanges();

            TempData["Success"] = $"User '{emp.FullName}' updated successfully.";
            return RedirectToAction("EditUser");
        }

        // ── POST: /User/ToggleActive  →  activate / deactivate ───────────────────
        [HttpPost]
        public ActionResult ToggleActive(int id)
        {
            if (!IsAdminLoggedIn())
                return Json(new { success = false });

            var emp = _db.Employees.Find(id);
            if (emp == null) return Json(new { success = false });

            emp.IsActive = !emp.IsActive;
            _db.SaveChanges();
            return Json(new { success = true, isActive = emp.IsActive });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}