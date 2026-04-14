using Newtonsoft.Json;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.DTOs.Payment.PaymentMethodDataType
{
    public class VisaPaymentDataDto : BasePaymentData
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
                [JsonProperty("redirectTo")]
                public string RedirectUrl { get; set; }
            }

        }
    }
}