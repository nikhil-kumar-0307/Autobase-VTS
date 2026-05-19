// Controllers/EmployeeDashboardController.cs
using System.Web.Mvc;
using autobase.Helpers;

namespace autobase.Controllers
{
    [RoleAuthorize("Employee")]
    public class EmployeeDashboardController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.EmployeeName = Session["EmployeeName"];
            ViewBag.Role = Session["Role"];
            return View();
        }
    }
}