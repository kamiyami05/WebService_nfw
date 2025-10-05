using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Controllers
{
    public class OrderHistoryController : BaseController
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();

        // GET: /OrderHistory/Index
        public ActionResult Index()
        {
            var currentUser = Session["CurrentUser"] as UserView;
            if (currentUser == null) return RedirectToAction("Login", "Login");

            var orders = _context.orders
                .Where(o => o.user_id == currentUser.Id)
                .Include(o => o.order_items.Select(oi => oi.product_variants.product))
                .Include(o => o.order_items.Select(oi => oi.product_variants.product_images))
                .OrderByDescending(o => o.created_at)
                .ToList()
                .Select(o => new OrderHistoryView
                {
                    OrderId = o.id,
                    OrderDate = o.created_at.Value,
                    Status = o.status,
                    TotalAmount = o.total,
                    Items = o.order_items.Select(oi => new OrderItemHistoryView
                    {
                        ProductName = oi.product_variants.product.name,
                        Color = oi.product_variants.color,
                        Size = oi.product_variants.size,
                        Quantity = oi.quantity,
                        Price = oi.price,
                        ImageUrl = oi.product_variants.product_images.FirstOrDefault(i => i.is_main == true)?.url
                                   ?? oi.product_variants.product_images.FirstOrDefault()?.url
                    }).ToList()
                }).ToList();

            ViewBag.Title = "Lịch sử mua hàng";
            return View(orders);
        }

        // GET: /OrderHistory/BuyAgain/5
        public ActionResult BuyAgain(int orderId)
        {
            var order = _context.orders
                .Include(o => o.order_items.Select(oi => oi.product_variants.product))
                .Include(o => o.order_items.Select(oi => oi.product_variants.product_images))
                .FirstOrDefault(o => o.id == orderId);

            if (order == null) return HttpNotFound();

            var checkoutItems = order.order_items.Select(item => new CartItemView
            {
                VariantId = item.variant_id,
                ProductId = item.product_variants.product_id,
                ProductName = item.product_variants.product.name,
                Color = item.product_variants.color,
                Size = item.product_variants.size,
                Price = item.price,
                Quantity = item.quantity,
                ImageUrl = item.product_variants.product_images.FirstOrDefault()?.url,
                MaxQuantity = (int)(item.product_variants.stock + item.quantity)
            }).ToList();

            TempData["CheckoutItems"] = checkoutItems;
            return RedirectToAction("Index", "Checkout");
        }

        [HttpPost]
        public ActionResult RequestReturn(int orderId)
        {
            using (var scope = new TransactionScope())
            {
                var order = _context.orders.Include(o => o.order_items)
                                .FirstOrDefault(o => o.id == orderId);

                if (order == null)
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng." });

                if (order.status != "Delivered" && order.status != "Processing" && order.status != "Shipped")
                {
                    return Json(new { success = false, message = "Không thể trả hàng với trạng thái đơn hàng hiện tại." });
                }

                order.status = "Cancelled";

                foreach (var item in order.order_items)
                {
                    var variant = _context.product_variants.FirstOrDefault(v => v.id == item.variant_id);
                    if (variant != null)
                    {
                        variant.stock += item.quantity;
                        variant.sold_count = (variant.sold_count ?? 0) - item.quantity;
                    }
                }

                _context.SaveChanges();
                scope.Complete();
            }

            return Json(new { success = true, message = "Yêu cầu trả hàng đã được ghi nhận. Trạng thái đơn hàng đã được cập nhật." });
        }
    }
}   