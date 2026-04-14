using Newtonsoft.Json;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.DTOs.Payment.PaymentMethodDataType
{
    public class MobileWalletsPaymentData : BasePaymentData
    {
        [JsonProperty("data")]
        public PaymentPayResponseDataDto Data { get; set; }
        public class PaymentPayResponseDataDto : BasePaymentData
        {
            [JsonProperty("invoice_id")]
            public int InvoiceId { get; set; }
            [JsonProperty("invoice_key")]
            public string InvoiceKey { get; set; }

            [JsonProperty("payment_data")]
            public PaymentDataDto PaymentData { get; set; }
            public class PaymentDataDto
            {
                [JsonProperty("meezaReference")]
                public string MeezaReference { get; set; }
                [JsonProperty("meezaQrCode")]
                public string MeezaQrCode { get; set; }
            }
        }
    }
}
