namespace eShop.Application.DTOs.Payment.Response
{
    public class PaymentInvoiceViewDto
    {
        public string PaymentMethodName { get; set; } = string.Empty;
        public string? InvoiceId { get; set; }
        public string? InvoiceKey { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? FawryCode { get; set; }
        public string? ExpireDate { get; set; }
        public string? MeezaReference { get; set; }
        public string? MeezaQrCode { get; set; }
        public string? RedirectUrl { get; set; }
    }
}
