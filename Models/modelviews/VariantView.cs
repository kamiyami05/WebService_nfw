using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebRestful_nfw.Models.modelviews
{
    public class VariantView
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; }
    }
}