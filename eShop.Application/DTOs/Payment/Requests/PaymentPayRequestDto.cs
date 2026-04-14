using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace eShop.Application.DTOs.Payment.Requests
{
    public class PaymentPayRequestDto
    {
        [JsonProperty("payment_method_id")]
        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; }

        [JsonProperty("invoice_number")]
        [JsonPropertyName("invoice_number")]
        public string InvoiceNumber { get; set; }

        [JsonProperty("cartTotal")]
        [JsonPropertyName("cartTotal")]
        public string CartTotal { get; set; }

        [JsonProperty("currency")]
        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonProperty("customer")]
        [JsonPropertyName("customer")]
        public CustomerDto Customer { get; set; }

        [JsonProperty("redirectionUrls")]
        [JsonPropertyName("redirectionUrls")]
        public RedirectionUrlsDto RedirectionUrls { get; set; }

        [JsonProperty("cartItems")]
        [JsonPropertyName("cartItems")]
        public List<CartItemsDto> CartItems { get; set; }
    }
}
