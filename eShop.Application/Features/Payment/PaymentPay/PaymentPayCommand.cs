using MediatR;
using eShop.Application.DTOs.Payment.Requests;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.Features.Payment.PaymentPay
{
    public record PaymentPayCommand(PaymentPayRequestDto paymentPayDto) : IRequest<BasePaymentData>;
}
