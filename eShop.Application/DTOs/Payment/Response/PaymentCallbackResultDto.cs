namespace eShop.Application.DTOs.Payment.Response
{
    public class PaymentCallbackResultDto
    {
        public string Status { get; set; } = string.Empty;
        public string? OrderId { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? TransactionId { get; set; }
        public string? Message { get; set; }
        public string UserMessage { get; set; } = string.Empty;
    }
}
