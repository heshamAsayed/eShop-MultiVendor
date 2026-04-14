using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.Application.Features.Cart.ClearCart;
using eShop.Application.DTOs.Payment.Requests;
using eShop.Application.Features.Payment.ConfirmPaymentCallback;
using eShop.Application.Features.Payment.GetPaymentCallbackResult;
using eShop.Application.Features.Payment.GetPaymentInvoiceView;
using eShop.Application.Features.Payment.GetPaymentMethod;
using eShop.Application.Features.Payment.PaymentPay;
using eShop.Application.DTOs.Payment.PaymentMethodDataType;
using eShop.Models.Payment;

namespace eShop.Controllers
{
    [Authorize]
    public class PaymentController(IMediator _mediator) : Controller
    {
        // GET: /Payment/GetPaymentMethod
        [HttpGet]
        public async Task<IActionResult> GetPaymentMethod()
        {
            var methods = await _mediator.Send(new GetPaymentMethodQuery());
            if (methods == null || !methods.Any())
                return NotFound(new { message = "No payment methods found" });

            return Ok(methods);
        }

        // POST: /Payment/Pay
        [HttpPost]
        public async Task<IActionResult> Pay([FromBody] PaymentPayRequestDto paymentPayDto)
        {
            if (paymentPayDto == null)
                return BadRequest(new { isSuccess = false, message = "Invalid request" });
            //paymentPayDto.CartTotal = paymentPayDto.
            var result = await _mediator.Send(new PaymentPayCommand(paymentPayDto));

            if (result == null)
                return Ok(new { isSuccess = false, message = "Payment failed" });

            return Ok(new { isSuccess = true, data = BuildPayResponsePayload(result) });
        }

        [AllowAnonymous]
        [HttpGet]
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

            TempData["PaymentStatus"] = result.Status;
            TempData["PaymentMessage"] = result.UserMessage;
            TempData["InvoiceNumber"] = result.InvoiceNumber;
            TempData["TransactionId"] = result.TransactionId;

            if (confirmation.IsSuccess && confirmation.Data != null)
                return RedirectToAction("Index", "Cart");

            if (!string.IsNullOrWhiteSpace(result.OrderId))
                return RedirectToAction("Index", "Cart");

            return RedirectToAction("Index", "Checkout");
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Fail(string? orderId, string? invoiceNumber, string? transactionId, string? message)
        {
            var result = await _mediator.Send(new GetPaymentCallbackResultQuery(
                "fail",
                orderId,
                invoiceNumber,
                transactionId,
                message));

            TempData["PaymentStatus"] = result.Status;
            TempData["PaymentMessage"] = result.UserMessage;
            TempData["InvoiceNumber"] = result.InvoiceNumber;
            TempData["TransactionId"] = result.TransactionId;

            return RedirectToAction("Index", "Checkout");
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Pending(string? orderId, string? invoiceNumber, string? transactionId, string? message)
        {
            var result = await _mediator.Send(new GetPaymentCallbackResultQuery(
                "pending",
                orderId,
                invoiceNumber,
                transactionId,
                message));

            TempData["PaymentStatus"] = result.Status;
            TempData["PaymentMessage"] = result.UserMessage;
            TempData["InvoiceNumber"] = result.InvoiceNumber;
            TempData["TransactionId"] = result.TransactionId;

            return RedirectToAction("Index", "Checkout");
        }

        [HttpGet]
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

            return View(result);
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
