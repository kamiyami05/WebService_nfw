using System.Web.Mvc;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Areas.Ad.AdControllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _repo = new CategoryRepository();

        public ActionResult Index()
        {
            ViewBag.Title = "Quản lý Danh mục";
            return View();
        }
        public ActionResult Create()
        {
            ViewBag.Title = "Thêm mới danh mục";
            return View(new CategoryView());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoryView model)
        {
            if (ModelState.IsValid)
            {
                if (_repo.Exists(model.Name))
                {
                    ModelState.AddModelError("Name", "Tên danh mục này đã tồn tại.");
                }
                else
                {
                    var categoryEntity = new category { name = model.Name };
                    _repo.Add(categoryEntity);

                    TempData["SuccessMessage"] = "Thêm danh mục thành công!";
                    return RedirectToAction("Index");
                }
            }

            ViewBag.Title = "Thêm mới danh mục";
            return View(model);
        }
        public ActionResult Edit(int id)
        {
            var cateEntity = _repo.GetById(id);
            if (cateEntity == null)
            {
                return HttpNotFound("Không tìm thấy danh mục.");
            }
            var model = new CategoryView
            {
                Id = cateEntity.id,
                Name = cateEntity.name
            };

            ViewBag.Title = "Chỉnh sửa Danh mục";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CategoryView model)
        {
            if (ModelState.IsValid)
            {
                var cateEntity = _repo.GetById(model.Id);
                if (cateEntity == null)
                {
                    return HttpNotFound("Không tìm thấy danh mục.");
                }
                cateEntity.name = model.Name;
                _repo.Update(cateEntity);

                TempData["SuccessMessage"] = "Cập nhật danh mục thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.Title = "Chỉnh sửa Danh mục";
            return View(model);
        }
    }
}