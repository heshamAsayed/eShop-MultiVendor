using Newtonsoft.Json;

namespace eShop.Application.DTOs.Payment.Response
{
    public abstract class BasePaymentData
    {
        [JsonProperty("status")]
        public string Status { get; set; }
    }

}
