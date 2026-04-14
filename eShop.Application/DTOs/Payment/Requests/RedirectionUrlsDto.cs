using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace eShop.Application.DTOs.Payment.Requests
{
    public class RedirectionUrlsDto
    {
        [JsonProperty("successUrl")]
        [JsonPropertyName("successUrl")]
        public string SuccessUrl { get; set; } = "https://dev.fawaterk.com/success";

        [JsonProperty("failUrl")]
        [JsonPropertyName("failUrl")]
        public string FailUrl { get; set; } = "https://dev.fawaterk.com/fail";

        [JsonProperty("pendingUrl")]
        [JsonPropertyName("pendingUrl")]
        public string PendingUrl { get; set; } = "https://dev.fawaterk.com/pending";
    }
}
