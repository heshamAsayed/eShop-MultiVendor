using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace eShop.Models.Payment
{
    public class PaymentInvoiceRequestModel
    {
        [FromQuery(Name = "orderId")]
        [JsonPropertyName("orderId")]
        public string? OrderId { get; set; }

        [FromQuery(Name = "paymentMethodName")]
        [JsonPropertyName("paymentMethodName")]
        public string? PaymentMethodName { get; set; }

        [FromQuery(Name = "invoiceId")]
        [JsonPropertyName("invoiceId")]
        public string? InvoiceId { get; set; }

        [FromQuery(Name = "invoiceKey")]
        [JsonPropertyName("invoiceKey")]
        public string? InvoiceKey { get; set; }

        [FromQuery(Name = "invoiceNumber")]
        [JsonPropertyName("invoiceNumber")]
        public string? InvoiceNumber { get; set; }

        [FromQuery(Name = "fawryCode")]
        [JsonPropertyName("fawryCode")]
        public string? FawryCode { get; set; }

        [FromQuery(Name = "expireDate")]
        [JsonPropertyName("expireDate")]
        public string? ExpireDate { get; set; }

        [FromQuery(Name = "meezaReference")]
        [JsonPropertyName("meezaReference")]
        public string? MeezaReference { get; set; }

        [FromQuery(Name = "meezaQrCode")]
        [JsonPropertyName("meezaQrCode")]
        public string? MeezaQrCode { get; set; }

        [FromQuery(Name = "redirectUrl")]
        [JsonPropertyName("redirectUrl")]
        public string? RedirectUrl { get; set; }
    }
}
