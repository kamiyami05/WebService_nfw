using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Utils;

namespace WebRestful_nfw.Controllers
{
    public class CheckoutController : BaseController
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();

        public ActionResult Index()
        {
            var checkoutItems = TempData["CheckoutItems"] as List<CartItemView>;
            if (checkoutItems == null || !checkoutItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }
            TempData.Keep("CheckoutItems");

            ViewBag.CurrentUser = Session["CurrentUser"] as UserView;
            return View(checkoutItems);
        }

        [HttpPost]
        public ActionResult BuyNow(int variantId, int quantity)
        {
            var variant = _context.product_variants
                .Include(v => v.product)
                .Include(v => v.product_images)
                .AsNoTracking()
                .FirstOrDefault(v => v.id == variantId);

            if (variant == null) return HttpNotFound();

            var item = new CartItemView
            {
                VariantId = variant.id,
                ProductId = variant.product_id,
                ProductName = variant.product.name,
                Color = variant.color,
                Size = variant.size,
                Price = variant.price,
                ImageUrl = variant.product_images.FirstOrDefault()?.url,
                Quantity = quantity,
                MaxQuantity = (int)variant.stock
            };
            TempData["CheckoutItems"] = new List<CartItemView> { item };
            return Json(new { success = true, redirectTo = Url.Action("Index", "Checkout") });
        }

        public ActionResult CheckoutFromCart()
        {
            var currentUser = Session["CurrentUser"] as UserView;
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Login");
            }

            var cartFromDb = GetCartFromDb(currentUser.Id);
            if (cartFromDb == null || !cartFromDb.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            TempData["CheckoutItems"] = cartFromDb;
            TempData["IsFromCart"] = true;

            return RedirectToAction("Index", "Checkout");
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PlaceOrder(CheckoutView model)
        {
            var currentUser = Session["CurrentUser"] as UserView;
            if (currentUser == null) return RedirectToAction("Login", "Login");

            var checkoutItems = TempData["CheckoutItems"] as List<CartItemView>;
            if (checkoutItems == null || !checkoutItems.Any()) return RedirectToAction("Index", "Cart");

            order newOrder;
            using (var scope = new TransactionScope())
            {
                newOrder = new order
                {
                    user_id = currentUser.Id,
                    total = checkoutItems.Sum(i => i.Quantity * i.Price) + 30000,
                    status = "Pending",
                    created_at = DateTime.Now
                };
                _context.orders.Add(newOrder);
                _context.SaveChanges();

                foreach (var item in checkoutItems)
                {
                    _context.order_items.Add(new order_items
                    {
                        order_id = newOrder.id,
                        variant_id = item.VariantId,
                        quantity = item.Quantity,
                        price = item.Price
                    });

                    var variantInDb = _context.product_variants.FirstOrDefault(v => v.id == item.VariantId);
                    if (variantInDb != null)
                    {
                        variantInDb.stock -= item.Quantity;
                        variantInDb.sold_count = (variantInDb.sold_count ?? 0) + item.Quantity;
                    }
                }
                _context.SaveChanges();
                scope.Complete();
            }
            if (model.PaymentMethod == "COD")
            {
                newOrder.status = "Processing";
                _context.SaveChanges();
                if (TempData["IsFromCart"] as bool? == true)
                {
                    Session.Remove("Cart");
                }

                return RedirectToAction("OrderSuccess", new { orderId = newOrder.id });
            }
            else if (model.PaymentMethod == "MoMo")
            {
                string endpoint = ConfigurationManager.AppSettings["MomoApiUrl"];
                string partnerCode = ConfigurationManager.AppSettings["PartnerCode"];
                string accessKey = ConfigurationManager.AppSettings["AccessKey"];
                string secretKey = ConfigurationManager.AppSettings["SecretKey"];
                string returnUrl = ConfigurationManager.AppSettings["ReturnUrl"];
                string notifyUrl = ConfigurationManager.AppSettings["NotifyUrl"];
                string orderId = newOrder.id + "_" + DateTime.Now.Ticks;
                string requestId = Guid.NewGuid().ToString();
                string orderInfo = "Thanh toan don hang " + orderId;
                string amount = newOrder.total.ToString("F0");
                string extraData = "";
                string rawHash = $"partnerCode={partnerCode}&accessKey={accessKey}&requestId={requestId}&amount={amount}&orderId={orderId}&orderInfo={orderInfo}&returnUrl={returnUrl}&notifyUrl={notifyUrl}&extraData={extraData}";
                string signature = crypto.signSHA256(rawHash, secretKey);

                JObject messagePayload = new JObject
                {
                    { "partnerCode", partnerCode },
                    { "accessKey", accessKey },
                    { "requestId", requestId },
                    { "amount", amount },
                    { "orderId", orderId },
                    { "orderInfo", orderInfo },
                    { "returnUrl", returnUrl },
                    { "notifyUrl", notifyUrl },
                    { "extraData", extraData },
                    { "requestType", "captureMoMoWallet" },
                    { "signature", signature }
                };
                string responseFromMomo = PaymentRequest.sendPaymentRequest(endpoint, messagePayload.ToString());
                JObject jmessage = JObject.Parse(responseFromMomo);
                System.Diagnostics.Debug.WriteLine("MoMo Response: " + responseFromMomo);

                if (jmessage.GetValue("errorCode").ToString() == "0")
                {
                    string payUrl = jmessage.GetValue("payUrl").ToString();
                    return Json(new { success = true, payUrl = payUrl });
                }
                else
                {
                    return Json(new { success = false, message = jmessage.ToString() });
                }
            }
            return View("Index");
        }
        public ActionResult OrderSuccess(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

        public ActionResult MoMoReturn()
        {
            string resultCode = Request.QueryString["errorCode"];
            string momoOrderId = Request.QueryString["orderId"];

            int orderDbId = 0;
            if (!string.IsNullOrEmpty(momoOrderId) && momoOrderId.Contains("_"))
            {
                int.TryParse(momoOrderId.Split('_')[0], out orderDbId);
            }
            else
            {
                int.TryParse(momoOrderId, out orderDbId);
            }

            var order = _context.orders.FirstOrDefault(o => o.id == orderDbId);

            var momoInfoEntity = new MomoInfo
            {
                OrderId = orderDbId.ToString(),
                OrderInfo = Request.QueryString["orderInfo"],
                Amount = Request.QueryString["amount"],
                FullName = (Session["CurrentUser"] as UserView)?.Username,
                DatePaid = DateTime.Now
            };

            _context.MomoInfoes.Add(momoInfoEntity);
            _context.SaveChanges();



            if (resultCode == "0" && order != null)
            {
                order.status = "Processing";
                _context.SaveChanges();
                if (TempData["IsFromCart"] as bool? == true)
                {
                    Session.Remove("Cart");
                }

                return RedirectToAction("OrderSuccess", new { orderId = order.id });
            }
            else
            {
                if (order != null)
                {
                    order.status = "Cancelled";
                    _context.SaveChanges();
                }
                TempData["Message"] = "Thanh toán thất bại hoặc đã bị hủy.";
                return RedirectToAction("OrderSuccess", new { orderId = order?.id ?? 0 });
            }
        }

    }
}

