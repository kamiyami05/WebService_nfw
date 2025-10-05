using System.Web.Mvc;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Areas.Ad.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderRepository _orderRepo = new OrderRepository();

        public ActionResult Index()
        {
            ViewBag.Title = "Quản lý Đơn hàng";
            return View();
        }

        public ActionResult Details(int id)
        {
            var orderDetails = _orderRepo.GetDetailsById(id);
            if (orderDetails == null)
            {
                return HttpNotFound();
            }
            ViewBag.Title = "Chi tiết Đơn hàng #" + id;
            return View(orderDetails);
        }
    }
}