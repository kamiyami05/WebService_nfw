using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WebRestful_nfw.Models.MoMo;

namespace WebRestful_nfw.Services
{
    public class MomoService
    {
        private readonly MomoOptionModel _options;

        public MomoService()
        {
            _options = new MomoOptionModel
            {
                MomoApiUrl = System.Configuration.ConfigurationManager.AppSettings["MomoApiUrl"],
                SecretKey = System.Configuration.ConfigurationManager.AppSettings["SecretKey"],
                AccessKey = System.Configuration.ConfigurationManager.AppSettings["AccessKey"],
                ReturnUrl = System.Configuration.ConfigurationManager.AppSettings["ReturnUrl"],
                NotifyUrl = System.Configuration.ConfigurationManager.AppSettings["NotifyUrl"],
                PartnerCode = System.Configuration.ConfigurationManager.AppSettings["PartnerCode"],
                RequestType = System.Configuration.ConfigurationManager.AppSettings["RequestType"]
            };
        }

        public async Task<MomoCreatePaymentResponseModel> CreatePaymentAsync(string orderId, string orderInfo, string amount)
        {
            string requestId = Guid.NewGuid().ToString();

            string rawHash = $"partnerCode={_options.PartnerCode}&accessKey={_options.AccessKey}&requestId={requestId}&amount={amount}&orderId={orderId}&orderInfo={orderInfo}&returnUrl={_options.ReturnUrl}&notifyUrl={_options.NotifyUrl}&extraData=";

            string signature = SignSHA256(rawHash, _options.SecretKey);

            var message = new Dictionary<string, string>
            {
                { "partnerCode", _options.PartnerCode },
                { "accessKey", _options.AccessKey },
                { "requestId", requestId },
                { "amount", amount },
                { "orderId", orderId },
                { "orderInfo", orderInfo },
                { "returnUrl", _options.ReturnUrl },
                { "notifyUrl", _options.NotifyUrl },
                { "extraData", "" },
                { "requestType", _options.RequestType },
                { "signature", signature }
            };

            using (var client = new HttpClient())
            {
                var response = await client.PostAsync(_options.MomoApiUrl, new StringContent(JsonConvert.SerializeObject(message), Encoding.UTF8, "application/json"));
                string result = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<MomoCreatePaymentResponseModel>(result);
            }
        }

        private string SignSHA256(string rawData, string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hashValue = hmac.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                return BitConverter.ToString(hashValue).Replace("-", "").ToLower();
            }
        }
    }
}
