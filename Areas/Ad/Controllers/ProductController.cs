using System.Web.Mvc;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Areas.Ad.AdControllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo = new ProductRepository();
        private readonly ICategoryRepository _categoryRepo = new CategoryRepository();

        public ActionResult Index()
        {
            ViewBag.Title = "Quản lý sản phẩm";
            return View();
        }

        public ActionResult Create()
        {
            ViewBag.Title = "Thêm mới sản phẩm";
            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "id", "name");
            return View(new ProductView());
        }

        public ActionResult Edit(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null) return HttpNotFound();

            ViewBag.Title = "Chỉnh sửa sản phẩm";
            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "id", "name", product.CategoryId);
            return View(product);
        }
    }
}