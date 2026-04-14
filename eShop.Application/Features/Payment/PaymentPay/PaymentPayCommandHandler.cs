using MediatR;
using eShop.Application.DTOs.Payment.Response;
using eShop.Application.Services.Interfaces.Orders;

namespace eShop.Application.Features.Payment.PaymentPay
{
    public class PaymentPayCommandHandler(IPaymentService _paymentService) : IRequestHandler<PaymentPayCommand, BasePaymentData>
    {
        public async Task<BasePaymentData> Handle(PaymentPayCommand request, CancellationToken cancellationToken)
        {
            //var data = new {

            return await _paymentService.Pay(request.paymentPayDto);
        }

    }
}

//[JsonProperty("payment_method_id")]
//public int PaymentMethodId { get; set; }
//[JsonProperty("invoice_number")]
//public string InvoiceNumber { get; set; }

//[JsonProperty("cartTotal")]
//public decimal CartTotal { get; set; }
//[JsonProperty("currency")]
//public string Currency { get; set; }
//public CustomerDto Customer { get; set; }

//public RedirectionUrlsDto RedirectionUrls { get; set; }

//public List<CartItemsDto> CartItems { get; set; }