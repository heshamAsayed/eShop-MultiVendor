using eShop.Application.DTOs.Payment.Requests;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.Services.Interfaces.Orders
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentMethodDto>> GetPaymentMethodsAsync();
        Task<BasePaymentData> Pay(PaymentPayRequestDto paymentPayDto);
    }

}
