using MediatR;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces.Orders;

namespace eShop.Application.Features.Payment.ConfirmPaymentCallback
{
    public class ConfirmPaymentCallbackCommandHandler(IOrderService orderService)
        : IRequestHandler<ConfirmPaymentCallbackCommand, ServiceResponse<GetOrderDto>>
    {
        public async Task<ServiceResponse<GetOrderDto>> Handle(ConfirmPaymentCallbackCommand request, CancellationToken cancellationToken)
        {
            return await orderService.ConfirmPaymentAsync(request.OrderId, request.InvoiceNumber);
        }
    }
}
