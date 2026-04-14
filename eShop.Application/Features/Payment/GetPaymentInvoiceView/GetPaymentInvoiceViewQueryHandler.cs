using MediatR;
using eShop.Application.DTOs.Payment.Response;

namespace eShop.Application.Features.Payment.GetPaymentInvoiceView
{
    public class GetPaymentInvoiceViewQueryHandler : IRequestHandler<GetPaymentInvoiceViewQuery, PaymentInvoiceViewDto>
    {
        public Task<PaymentInvoiceViewDto> Handle(GetPaymentInvoiceViewQuery request, CancellationToken cancellationToken)
        {
            var result = new PaymentInvoiceViewDto
            {
                PaymentMethodName = request.PaymentMethodName ?? "Payment",
                InvoiceId = request.InvoiceId,
                InvoiceKey = request.InvoiceKey,
                InvoiceNumber = request.InvoiceNumber,
                FawryCode = request.FawryCode,
                ExpireDate = request.ExpireDate,
                MeezaReference = request.MeezaReference,
                MeezaQrCode = request.MeezaQrCode,
                RedirectUrl = request.RedirectUrl
            };

            return Task.FromResult(result);
        }
    }
}
