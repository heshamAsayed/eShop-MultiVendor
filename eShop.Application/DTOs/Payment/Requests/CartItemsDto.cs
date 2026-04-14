using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace eShop.Application.DTOs.Payment.Requests
{
    public class CartItemsDto
    {
        [JsonProperty("name")]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonProperty("price")]
        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonProperty("quantity")]
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }
    }
}
