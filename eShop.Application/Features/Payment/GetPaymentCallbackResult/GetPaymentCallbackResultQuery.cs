using MediatR;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.Features.Payment.GetPaymentCallbackResult
{
    public record GetPaymentCallbackResultQuery(
        string Status,
        string? OrderId,
        string? InvoiceNumber,
        string? TransactionId,
        string? Message) : IRequest<PaymentCallbackResultDto>;
}
