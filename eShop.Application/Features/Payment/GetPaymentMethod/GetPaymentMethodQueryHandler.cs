using MediatR;
using eShop.Application.DTOs.Payment.Response;
using eShop.Application.Services.Interfaces.Orders;

namespace eShop.Application.Features.Payment.GetPaymentMethod
{
    public class GetPaymentMethodQueryHandler(IPaymentService _paymentService) : IRequestHandler<GetPaymentMethodQuery, IEnumerable<PaymentMethodDto>>
    {
        public async Task<IEnumerable<PaymentMethodDto>> Handle(GetPaymentMethodQuery request, CancellationToken cancellationToken)
        {
            return await _paymentService.GetPaymentMethodsAsync();
        }
    }
}