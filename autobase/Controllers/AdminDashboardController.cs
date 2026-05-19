// Controllers/AdminDashboardController.cs
using System.Web.Mvc;
using autobase.Helpers;

namespace autobase.Controllers
{
    [RoleAuthorize("SuperAdmin", "Admin")]
    public class AdminDashboardController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.EmployeeName = Session["EmployeeName"];
            ViewBag.Role = Session["Role"];
            return View();
        }
    }
}