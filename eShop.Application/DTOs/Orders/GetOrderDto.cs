namespace eShop.Application.DTOs.Orders
{
    public class GetOrderDto
    {
        public string Id { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string? PaymentMethodName { get; set; }
        public string? PaymentInvoiceNumber { get; set; }
        public string? PaymentInvoiceId { get; set; }
        public string? PaymentInvoiceKey { get; set; }
        public string? PaymentReferenceCode { get; set; }
        public string? PaymentReferenceQrCode { get; set; }
        public DateTime? PaymentReferenceExpiresAt { get; set; }
        public List<GetOrderItemDto> Items { get; set; } = new();
    }
}
