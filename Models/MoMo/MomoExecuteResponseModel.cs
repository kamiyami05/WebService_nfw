using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebRestful_nfw.Models.MoMo
{
    public class MomoExecuteResponseModel
    {
        public string OrderId { get; set; }
        public string Amount { get; set; }
        public string OrderInfo { get; set; }
    }
}