using Newtonsoft.Json;

namespace eShop.Application.DTOs.Payment.Response
{
    public class PaymentPayResponseDto<T> : BasePaymentData where T : class
    {

        [JsonProperty("data")]
        public PaymentPayResponseDataDto<T> Data { get; set; }

    }

    public class PaymentPayResponseDataDto<T> where T : class
    {
        [JsonProperty("invoice_id")]
        public int InvoiceId { get; set; }
        [JsonProperty("invoice_key")]
        public string InvoiceKey { get; set; }

        [JsonProperty("payment_data")]
        public T PaymentData { get; set; }
    }

}
