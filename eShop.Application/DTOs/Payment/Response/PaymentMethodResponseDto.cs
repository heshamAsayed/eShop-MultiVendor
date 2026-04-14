using Newtonsoft.Json;

namespace eShop.Application.DTOs.Payment.Response
{
    public class PaymentMethodResponseDto
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("vendorSettingsData")]
        public VendorSettingsData? VendorSettingsData { get; set; }

        [JsonProperty("data")]
        public List<PaymentMethodDto> Data { get; set; }
    }
}

