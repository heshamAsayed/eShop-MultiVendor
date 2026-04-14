using MediatR;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.Features.Payment.GetPaymentCallbackResult
{
    public class GetPaymentCallbackResultQueryHandler
        : IRequestHandler<GetPaymentCallbackResultQuery, PaymentCallbackResultDto>
    {
        public Task<PaymentCallbackResultDto> Handle(GetPaymentCallbackResultQuery request, CancellationToken cancellationToken)
        {
            var normalizedStatus = request.Status?.Trim().ToLowerInvariant() ?? "unknown";

            var userMessage = normalizedStatus switch
            {
                "success" => "Payment completed successfully.",
                "fail" => "Payment failed. Please try again or choose another payment method.",
                "pending" => "Payment is still pending. We will confirm it once the provider responds.",
                _ => "Payment status was received."
            };

            if (!string.IsNullOrWhiteSpace(request.Message))
            {
                userMessage = request.Message;
            }

            var result = new PaymentCallbackResultDto
            {
                Status = normalizedStatus,
                OrderId = request.OrderId,
                InvoiceNumber = request.InvoiceNumber,
                TransactionId = request.TransactionId,
                Message = request.Message,
                UserMessage = userMessage
            };

            return Task.FromResult(result);
        }
    }
}
