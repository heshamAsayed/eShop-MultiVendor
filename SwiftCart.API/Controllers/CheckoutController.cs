using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.API.Models;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.Features.Order.CreateOrder;
using SwiftCart.Application.Features.Order.GetOrderById;
using System.Security.Claims;

namespace SwiftCart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CheckoutController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CheckoutController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST: api/checkout/process
        [HttpPost("process")]
        public async Task<IActionResult> ProcessCheckout([FromBody] CreateOrderDto orderDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access"));

            orderDto.UserId = userId;

            var result = await _mediator.Send(new CreateOrderCommand(userId, orderDto));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to create order"));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Order placed successfully!"));
        }

        // GET: api/checkout/confirmation/{orderId}
        [HttpGet("confirmation/{orderId}")]
        public async Task<IActionResult> OrderConfirmation(string orderId)
        {
            var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

            if (!result.IsSuccess)
                return NotFound(ApiResponse<object>.Fail("Order not found"));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Order details retrieved successfully"));
        }
    }
}
