using System;
using System.Collections.Generic;

namespace WebRestful_nfw.Models.modelviews
{
    public class ReviewView
    {
        public string UserName { get; set; }
        public string UserImage { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string CreatedAt { get; set; }
        public List<string> ImageUrls { get; set; }
    }
}