using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();
        public IEnumerable<OrderView> GetAll(string status = null)
        {
            var query = _context.orders.Include(o => o.user).AsQueryable();
            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                query = query.Where(o => o.status == status);
            }
            return query
                .OrderByDescending(o => o.created_at)
                .ToList()
                .Select(o => new OrderView
                {
                    Id = o.id,
                    CustomerName = o.user.name,
                    OrderDate = o.created_at.HasValue ? o.created_at.Value.ToString("dd/MM/yyyy HH:mm") : "N/A",
                    TotalAmount = o.total,
                    Status = o.status
                }).ToList();
        }

        public OrderDetailView GetDetailsById(int orderId)
        {
            var order = _context.orders
                .Include(o => o.user)
                .Include(o => o.order_items.Select(oi => oi.product_variants.product))
                .Include(o => o.order_items.Select(oi => oi.product_variants.product_images))
                .FirstOrDefault(o => o.id == orderId);

            if (order == null) return null;

            return new OrderDetailView
            {
                OrderId = order.id,
                OrderDate = order.created_at.Value.ToString("dd/MM/yyyy HH:mm"),
                Status = order.status,
                TotalAmount = order.total,
                CustomerName = order.user?.name,
                ShippingAddress = order.user?.address,
                ShippingPhone = order.user?.phone,
                Items = order.order_items.Select(oi => new OrderItemHistoryView
                {
                    ProductName = oi.product_variants.product.name,
                    Color = oi.product_variants.color,
                    Size = oi.product_variants.size,
                    Quantity = oi.quantity,
                    Price = oi.price,
                    ImageUrl = oi.product_variants.product_images.FirstOrDefault()?.url
                }).ToList()
            };
        }

        public bool UpdateStatus(int orderId, string newStatus)
        {
            var order = _context.orders.Find(orderId);
            if (order == null) return false;

            var validStatuses = new[] { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" };
            if (!validStatuses.Contains(newStatus)) return false;

            order.status = newStatus;
            _context.SaveChanges();
            return true;
        }
    }
}