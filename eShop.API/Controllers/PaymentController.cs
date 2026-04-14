using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.Payment.PaymentMethodDataType;
using eShop.Application.DTOs.Payment.Requests;
using eShop.Application.Features.Cart.ClearCart;
using eShop.Application.Features.Payment.ConfirmPaymentCallback;
using eShop.Application.Features.Payment.GetPaymentCallbackResult;
using eShop.Application.Features.Payment.GetPaymentInvoiceView;
using eShop.Application.Features.Payment.GetPaymentMethod;
using eShop.Application.Features.Payment.PaymentPay;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetPaymentMethod()
        {
            var methods = await _mediator.Send(new GetPaymentMethodQuery());
            if (methods == null || !methods.Any())
                return NotFound(ApiResponse<object>.Fail("No payment methods found"));

            return Ok(ApiResponse<object>.SuccessResponse(methods, "Payment methods loaded successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> Pay([FromBody] PaymentPayRequestDto paymentPayDto)
        {
            if (paymentPayDto == null)
                return BadRequest(ApiResponse<object>.Fail("Invalid request"));

            var result = await _mediator.Send(new PaymentPayCommand(paymentPayDto));
            if (result == null)
                return BadRequest(ApiResponse<object>.Fail("Payment failed."));

            return Ok(ApiResponse<object>.SuccessResponse(BuildPayResponsePayload(result), "Payment initialized successfully"));
        }

        [AllowAnonymous]
        [HttpGet("success")]
        public async Task<IActionResult> Success(string? orderId, string? invoiceNumber, string? transactionId, string? message)
        {
            var confirmation = await _mediator.Send(new ConfirmPaymentCallbackCommand(orderId, invoiceNumber));
            if (confirmation.IsSuccess && confirmation.Data != null)
            {
                await _mediator.Send(new ClearCartCommand(confirmation.Data.UserId));
            }

            var result = await _mediator.Send(new GetPaymentCallbackResultQuery(
                "success",
                confirmation.Data?.Id ?? orderId,
                confirmation.Data?.PaymentInvoiceNumber ?? invoiceNumber,
                transactionId,
                message));

            return Ok(ApiResponse<object>.SuccessResponse(result, result.UserMessage));
        }

        [AllowAnonymous]
        [HttpGet("fail")]
        public async Task<IActionResult> Fail(string? orderId, string? invoiceNumber, string? transactionId, string? message)
        {
            var result = await _mediator.Send(new GetPaymentCallbackResultQuery(
                "fail",
                orderId,
                invoiceNumber,
                transactionId,
                message));

            return Ok(ApiResponse<object>.SuccessResponse(result, result.UserMessage));
        }

        [AllowAnonymous]
        [HttpGet("pending")]
        public async Task<IActionResult> Pending(string? orderId, string? invoiceNumber, string? transactionId, string? message)
        {
            var result = await _mediator.Send(new GetPaymentCallbackResultQuery(
                "pending",
                orderId,
                invoiceNumber,
                transactionId,
                message));

            return Ok(ApiResponse<object>.SuccessResponse(result, result.UserMessage));
        }

        [HttpGet("invoice")]
        public async Task<IActionResult> Invoice([FromQuery] PaymentInvoiceRequestModel request)
        {
            var result = await _mediator.Send(new GetPaymentInvoiceViewQuery(
                request.PaymentMethodName,
                request.InvoiceId,
                request.InvoiceKey,
                request.InvoiceNumber,
                request.FawryCode,
                request.ExpireDate,
                request.MeezaReference,
                request.MeezaQrCode,
                request.RedirectUrl));

            return Ok(ApiResponse<object>.SuccessResponse(result, "Payment invoice data loaded"));
        }

        private static object BuildPayResponsePayload(eShop.Application.DTOs.Payment.Response.BasePaymentData result)
        {
            return result switch
            {
                FawryPaymentData.PaymentPayResponseDataDto fawry => new
                {
                    invoice_id = fawry.InvoiceId,
                    invoice_key = fawry.InvoiceKey,
                    payment_data = new
                    {
                        fawryCode = fawry.PaymentData?.FawryCode,
                        expireDate = fawry.PaymentData?.ExpireDate
                    }
                },
                MobileWalletsPaymentData.PaymentPayResponseDataDto wallet => new
                {
                    invoice_id = wallet.InvoiceId,
                    invoice_key = wallet.InvoiceKey,
                    payment_data = new
                    {
                        meezaReference = wallet.PaymentData?.MeezaReference,
                        meezaQrCode = wallet.PaymentData?.MeezaQrCode
                    }
                },
                VisaPaymentDataDto.PaymentPayResponseDataDto visa => new
                {
                    invoice_id = visa.InvoiceId,
                    invoice_key = visa.InvoiceKey,
                    payment_data = new
                    {
                        redirectTo = visa.PaymentData?.RedirectUrl
                    }
                },
                PaymentData.PaymentPayResponseDataDto normal => new
                {
                    invoice_id = normal.InvoiceId,
                    invoice_key = normal.InvoiceKey,
                    payment_data = new
                    {
                        redirectTo = normal.PaymentData?.RedirectUrl
                    }
                },
                _ => new { }
            };
        }
    }
}
