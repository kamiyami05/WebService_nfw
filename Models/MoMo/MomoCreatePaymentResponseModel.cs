using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebRestful_nfw.Models.MoMo
{
    public class MomoCreatePaymentResponseModel
    {
        public string RequestId { get; set; }
        public string ErrorCode { get; set; }
        public string OrderId { get; set; }
        public string Message { get; set; }
        public string LocalMessage { get; set; }
        public string requestType { get; set; }
        public string PayUrl { get; set; }
        public string Signature { get; set; }
        public string QrCodeUrl { get; set; }
        public string DeepLink { get; set; }
        public string DeepLinkWebInApp { get; set; }

    }
}