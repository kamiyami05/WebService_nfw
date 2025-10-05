using System.Collections.Generic;

namespace WebRestful_nfw.Models.modelviews
{
    public class ReviewSubmitView
    {
        public int ProductId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public List<string> ImageUrls { get; set; }
    }
}