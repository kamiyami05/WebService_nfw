using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebRestful_nfw.Models.modelviews
{
    public class OrderView
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}