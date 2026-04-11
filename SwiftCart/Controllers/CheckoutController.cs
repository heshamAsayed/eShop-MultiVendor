using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Features.Order.CreateOrder;
using SwiftCart.Application.Features.Order.GetOrderById;
using SwiftCart.Application.DTOs.Orders;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IMediator _mediator;

        public CheckoutController(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessCheckout(CreateOrderDto orderDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            orderDto.UserId = userId;

            var result = await _mediator.Send(new CreateOrderCommand(userId, orderDto));

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Message ?? "Failed to create order";
                return RedirectToAction("Index");
            }

            TempData["Success"] = "Order placed successfully!";
            return RedirectToAction("OrderConfirmation", new { orderId = result.Data.Id });
        }

        [HttpGet]
        public async Task<IActionResult> OrderConfirmation(string orderId)
        {
            var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }
    }
}
