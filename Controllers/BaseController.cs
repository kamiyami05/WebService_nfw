using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Controllers
{
    public class BaseController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var categoryRepo = new CategoryRepository();
            var categories = categoryRepo.GetAll().Select(c => new CategoryView { Id = c.id, Name = c.name }).ToList();
            ViewBag.Categories = categories;
            var currentUser = Session["CurrentUser"] as UserView;
            int cartCount = 0;
            if (currentUser != null)
            {
                using (var db = new outerity_shopEntities())
                {
                    var cart = db.carts.FirstOrDefault(c => c.user_id == currentUser.Id);
                    if (cart != null)
                    {
                        cartCount = db.cart_items.Where(ci => ci.cart_id == cart.id).Sum(ci => (int?)ci.quantity) ?? 0;
                    }
                }
            }
            ViewBag.CartItemCount = cartCount;
        }
    }
}