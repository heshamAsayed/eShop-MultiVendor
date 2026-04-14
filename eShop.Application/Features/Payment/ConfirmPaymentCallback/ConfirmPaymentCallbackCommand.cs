using MediatR;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Payment.ConfirmPaymentCallback
{
    public record ConfirmPaymentCallbackCommand(string? OrderId, string? InvoiceNumber)
        : IRequest<ServiceResponse<GetOrderDto>>;
}
