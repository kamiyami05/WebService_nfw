using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IProductRepository _productRepo = new ProductRepository();

        // GET: Home
        public ActionResult Index(int? cateId, string searchQuery)
        {
            var allProducts = _productRepo.GetAll();
            if (cateId.HasValue)
            {
                allProducts = allProducts.Where(p => p.CategoryId == cateId.Value).ToList();
                ViewBag.SelectedCategoryId = cateId.Value;
            }
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                allProducts = allProducts.Where(p => p.Name.ToLower().Contains(searchQuery.ToLower())).ToList();
                ViewBag.SearchQuery = searchQuery;
            }
            ViewBag.Viewed = Session["viewedProducts"] as List<ProductView>;
            ViewBag.Title = "Trang chủ";
            return View(allProducts.ToList());
        }

        [HttpPost]
        public ActionResult ClearViewed()
        {
            Session.Remove("viewedProducts");
            return RedirectToAction("Index");
        }
    }
}