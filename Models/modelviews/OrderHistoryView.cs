    using System;
using System.Collections.Generic;

namespace WebRestful_nfw.Models.modelviews
{
    public class OrderItemHistoryView
    {
        public string ProductName { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class OrderHistoryView
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemHistoryView> Items { get; set; }
    }
}