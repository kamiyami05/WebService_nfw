using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Controllers
{
    public class ProDetailController : BaseController
    {
        private readonly IProductRepository _productRepo = new ProductRepository();
        private readonly IReviewRepository _reviewRepo = new ReviewRepository();

        public ActionResult Index(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Yêu cầu cần có ID sản phẩm.");
            }
            var productViewModel = _productRepo.GetById(id.Value);
            if (productViewModel == null)
            {
                return HttpNotFound();
            }

            if (productViewModel.CategoryId.HasValue)
            {
                ViewBag.RelatedProducts = _productRepo.GetRelatedProducts(productViewModel.CategoryId.Value, id.Value);
            }
            ViewBag.Reviews = _reviewRepo.GetByProductId(id.Value);

            return View(productViewModel);
        }
    }
}