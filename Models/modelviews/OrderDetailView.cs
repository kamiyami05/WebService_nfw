using System;
using System.Collections.Generic;

namespace WebRestful_nfw.Models.modelviews
{
    public class OrderDetailView
    {
        public int OrderId { get; set; }
        public string OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }

        public string CustomerName { get; set; }
        public string ShippingAddress { get; set; }
        public string ShippingPhone { get; set; }

        public List<OrderItemHistoryView> Items { get; set; }

        public OrderDetailView()
        {
            Items = new List<OrderItemHistoryView>();
        }
    }
}