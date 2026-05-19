// Controllers/AccountController.cs
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using autobase.Data;
using autobase.Helpers;
using autobase.Models.DTOs;

namespace autobase.Controllers
{
    public class AccountController : Controller
    {
        private readonly AutobaseDbContext _db = new AutobaseDbContext();

        // GET: /Login  (default route)
        [HttpGet]
        public ActionResult Login()
        {
            if (Request.IsAuthenticated)
                return RedirectToDashboard();
            return View();
        }

        // POST: /Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginDto model, string returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);

            var employee = _db.Employees
                .FirstOrDefault(e => e.EmployeeNumber == model.EmployeeNumber && e.IsActive);

            if (employee == null || !PasswordHelper.VerifyPassword(model.Password, employee.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid employee number or password.");
                return View(model);
            }

            // Update last login
            employee.LastLoginAt = DateTime.Now;
            _db.SaveChanges();

            // Set auth cookie
            FormsAuthentication.SetAuthCookie(employee.EmployeeNumber, model.RememberMe);

            // Store session data
            Session["EmployeeId"] = employee.Id;
            Session["EmployeeName"] = employee.FullName;
            Session["EmployeeNumber"] = employee.EmployeeNumber;
            Session["Role"] = employee.Role;

            // Honor returnUrl if safe, otherwise go to role dashboard
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToDashboard();
        }

        // GET: Account/Logout
        [Authorize]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Account");
        }

        // ── helpers ──────────────────────────────────────────────────────────
        // Controllers/AccountController.cs — only RedirectToDashboard() changes
        private ActionResult RedirectToDashboard()
        {
            var role = Session["Role"]?.ToString()
                       ?? _db.Employees
                              .Where(e => e.EmployeeNumber == User.Identity.Name)
                              .Select(e => e.Role)
                              .FirstOrDefault();

            switch (role)
            {
                case "SuperAdmin":
                case "Admin":
                    return RedirectToAction("Index", "AdminDashboard");
                default:                    // "Employee"
                    return RedirectToAction("Index", "EmployeeDashboard");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}