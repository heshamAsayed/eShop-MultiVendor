using MediatR;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.Features.Payment.GetPaymentInvoiceView
{
    public record GetPaymentInvoiceViewQuery(
        string? PaymentMethodName,
        string? InvoiceId,
        string? InvoiceKey,
        string? InvoiceNumber,
        string? FawryCode,
        string? ExpireDate,
        string? MeezaReference,
        string? MeezaQrCode,
        string? RedirectUrl) : IRequest<PaymentInvoiceViewDto>;
}
