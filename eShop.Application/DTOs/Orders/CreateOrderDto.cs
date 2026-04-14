using System.ComponentModel.DataAnnotations;

namespace eShop.Application.DTOs.Orders
{
    public class CreateOrderDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public List<CreateOrderItemDto> Items { get; set; } = new();

        [Required]
        public string ShippingAddress { get; set; } = string.Empty;

        public string? Status { get; set; }
        public string? PaymentMethodName { get; set; }
        public string? PaymentInvoiceNumber { get; set; }
        public string? PaymentInvoiceId { get; set; }
        public string? PaymentInvoiceKey { get; set; }
        public string? PaymentReferenceCode { get; set; }
        public string? PaymentReferenceQrCode { get; set; }
        public DateTime? PaymentReferenceExpiresAt { get; set; }
    }
}
