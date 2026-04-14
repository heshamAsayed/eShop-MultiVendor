using Newtonsoft.Json;

namespace eShop.Application.DTOs.Payment.Response
{
    public class PaymentMethodDto
    {
        [JsonProperty("paymentId")]
        public int PaymentId { get; set; }
        [JsonProperty("name_en")]
        public string NameEn { get; set; }
        [JsonProperty("name_ar")]
        public string NameAr { get; set; }
        [JsonProperty("redirect")]
        public string Redirect { get; set; }
        [JsonProperty("logo")]
        public string Logo { get; set; }
    }
}