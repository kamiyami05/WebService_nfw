using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebRestful_nfw.Models.modelviews
{
    public class MomoInfoModel
    {

        public int Id { get; set; }
        public string OrderId { get; set; }
        public string OrderInfo { get; set; }
        public string FullName { get; set; }
        public string Amount { get; set; }
        public DateTime DatePaid { get; set; }
    }
}