using System;
using System.Collections.Generic;

namespace WebRestful_nfw.Models.modelviews
{
    public class ProductView
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? CategoryId { get; set; }
        public List<VariantView> Variants { get; set; }
        public string CategoryName { get; set; }
        public string MainImageUrl { get; set; }
        public int TotalStock { get; set; }
        public int TotalSoldCount { get; set; }
        public ProductView()
        {
            Variants = new List<VariantView>();
        }
    }
}