using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Controllers
{
    public class CartController : BaseController
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();

        public ActionResult Index()
        {
            var currentUser = Session["CurrentUser"] as UserView;
            if (currentUser == null) return RedirectToAction("Login", "Login");
            var cartViewModel = GetCartFromDb(currentUser.Id);
            return View(cartViewModel);
        }

        [HttpPost]
        public ActionResult AddToCart(int variantId, int quantity)
        {
            var currentUser = Session["CurrentUser"] as UserView;
            if (currentUser == null) return Json(new { success = false, message = "Vui lòng đăng nhập." });

            var variant = _context.product_variants.Find(variantId);
            if (variant == null) return Json(new { success = false, message = "Sản phẩm không tồn tại!" });

            var userCart = _context.carts.FirstOrDefault(c => c.user_id == currentUser.Id);
            if (userCart == null)
            {
                userCart = new cart { user_id = currentUser.Id, created_at = DateTime.Now };
                _context.carts.Add(userCart);
                _context.SaveChanges();
            }
            userCart.updated_at = DateTime.Now;

            var cartItem = _context.cart_items.FirstOrDefault(ci => ci.cart_id == userCart.id && ci.variant_id == variantId);
            if (cartItem != null)
            {
                cartItem.quantity += quantity;
            }
            else
            {
                _context.cart_items.Add(new cart_items { cart_id = userCart.id, variant_id = variantId, quantity = quantity });
            }
            _context.SaveChanges();

            int newCartCount = GetCurrentUserCartCount(currentUser.Id);
            return Json(new { success = true, message = "Thêm vào giỏ hàng thành công!", newCount = newCartCount });
        }

        [HttpPost]
        public ActionResult UpdateCart(int variantId, int quantity)
        {
            var currentUser = Session["CurrentUser"] as UserView;
            if (currentUser == null) return new HttpStatusCodeResult(401);

            var userCart = _context.carts.FirstOrDefault(c => c.user_id == currentUser.Id);
            if (userCart == null) return Json(new { success = false });

            var itemToUpdate = _context.cart_items.FirstOrDefault(ci => ci.cart_id == userCart.id && ci.variant_id == variantId);

            if (itemToUpdate != null)
            {
                if (quantity > 0)
                {
                    itemToUpdate.quantity = quantity;
                }
                else
                {
                    _context.cart_items.Remove(itemToUpdate);
                }
                _context.SaveChanges();
            }

            int newCount = GetCurrentUserCartCount(currentUser.Id);
            decimal newTotal = GetCartFromDb(currentUser.Id).Sum(item => item.Quantity * item.Price);

            return Json(new { success = true, newCount, newTotal = newTotal.ToString("N0") });
        }

        [HttpPost]
        public ActionResult RemoveFromCart(int variantId)
        {
            var currentUser = Session["CurrentUser"] as UserView;
            if (currentUser == null) return new HttpStatusCodeResult(401);

            var userCart = _context.carts.FirstOrDefault(c => c.user_id == currentUser.Id);
            if (userCart == null) return Json(new { success = false });

            var itemToRemove = _context.cart_items.FirstOrDefault(ci => ci.cart_id == userCart.id && ci.variant_id == variantId);
            if (itemToRemove != null)
            {
                _context.cart_items.Remove(itemToRemove);
                _context.SaveChanges();
            }

            int newCount = GetCurrentUserCartCount(currentUser.Id);
            decimal newTotal = GetCartFromDb(currentUser.Id).Sum(item => item.Quantity * item.Price);

            return Json(new { success = true, newCount, newTotal = newTotal.ToString("N0") });
        }

        private List<CartItemView> GetCartFromDb(int userId)
        {
            var userCart = _context.carts.FirstOrDefault(c => c.user_id == userId);
            if (userCart == null) return new List<CartItemView>();

            return _context.cart_items
                .Where(ci => ci.cart_id == userCart.id)
                .Include(ci => ci.product_variants.product)
                .Include(ci => ci.product_variants.product_images)
                .Select(ci => new CartItemView
                {
                    VariantId = ci.variant_id,
                    ProductId = ci.product_variants.product_id,
                    ProductName = ci.product_variants.product.name,
                    Color = ci.product_variants.color,
                    Size = ci.product_variants.size,
                    Price = ci.product_variants.price,
                    Quantity = ci.quantity,
                    MaxQuantity = (int)ci.product_variants.stock,
                    ImageUrl = ci.product_variants.product_images.FirstOrDefault(img => img.is_main == true).url ?? ci.product_variants.product_images.FirstOrDefault().url
                })
                .ToList();
        }

        private int GetCurrentUserCartCount(int userId)
        {
            var cart = _context.carts.FirstOrDefault(c => c.user_id == userId);
            if (cart != null)
            {
                return _context.cart_items.Where(ci => ci.cart_id == cart.id).Sum(ci => (int?)ci.quantity) ?? 0;
            }
            return 0;
        }
    }
}