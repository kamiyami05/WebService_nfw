using System.Web.Mvc;

namespace WebRestful_nfw.Areas.Ad.Controllers
{
    public class DashboardController : Controller
    {
        // GET: Ad/Dashboard
        public ActionResult Index()
        {
            ViewBag.Title = "Bảng điều khiển";
            return View();
        }
    }
}