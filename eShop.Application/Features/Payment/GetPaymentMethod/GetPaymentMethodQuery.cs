using MediatR;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.Features.Payment.GetPaymentMethod
{
    public record GetPaymentMethodQuery : IRequest<IEnumerable<PaymentMethodDto>>;
}