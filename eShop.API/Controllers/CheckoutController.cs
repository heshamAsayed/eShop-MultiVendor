using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.Orders;
using eShop.Application.Features.Cart.ClearCart;
using eShop.Application.Features.Order.CreateOrder;
using eShop.Application.Features.Order.GetOrderById;
using System.Security.Claims;

namespace eShop.API.Controllers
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

        // GET: api/checkout/data
        [HttpGet("data")]
        public IActionResult GetData()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access"));

            return Ok(ApiResponse<object>.SuccessResponse(new { userId }, "Checkout context loaded"));
        }

        // GET: api/checkout/index
        [HttpGet("index")]
        public IActionResult Index()
        {
            return Ok(ApiResponse<object>.SuccessResponse(null, "Checkout index"));
        }

        // GET: api/checkout/view
        [HttpGet("view")]
        public IActionResult View()
        {
            return Ok(ApiResponse<object>.SuccessResponse(null, "Checkout view"));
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

            if (!string.Equals(orderDto.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                await _mediator.Send(new ClearCartCommand(userId));
            }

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
