using System;
using System.Linq;
using System.Web;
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

        // GET: Account/Login
        [HttpGet]
        public ActionResult Login()
        {
            // If already authenticated, redirect to home
            if (Request.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: Account/Login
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

            // Create Forms Authentication ticket
            FormsAuthentication.SetAuthCookie(employee.EmployeeNumber, model.RememberMe);

            // Store user info in session
            Session["EmployeeId"] = employee.Id;
            Session["EmployeeName"] = employee.FullName;
            Session["EmployeeNumber"] = employee.EmployeeNumber;
            Session["Role"] = employee.Role;

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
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

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
