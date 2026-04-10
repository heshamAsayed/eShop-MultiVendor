using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Features.Order.CreateOrder;
using SwiftCart.Application.Features.Order.GetOrderById;
using SwiftCart.Application.Features.Order.GetUserOrders;
using System.Security.Claims;

namespace SwiftCart.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ILogger<OrderController> _logger;

        public OrderController(
            IMapper mapper,
            IMediator mediator,
            ILogger<OrderController> logger)
        {
            _mapper = mapper;
            _mediator = mediator;
            _logger = logger;
        }

        // ==============================
        // Helper: Get Current User ID
        // ==============================
        private string? GetCurrentUserId()
        {
            if (!User.Identity!.IsAuthenticated)
                return null;

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(userId) ? null : userId;
        }

        // ==============================
        // GET: api/order
        // ==============================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserOrders()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetUserOrdersQuery(userId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user orders");
                return StatusCode(500, new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Server error: {ex.Message}"
                });
            }
        }

        // ==============================
        // GET: api/order/{orderId}
        // ==============================
        [HttpGet("{orderId}")]
        [Authorize]
        public async Task<IActionResult> GetOrderById(string orderId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(orderId))
                    return BadRequest(new { message = "Order ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

                if (!result.IsSuccess || result.Data == null)
                    return NotFound(new { message = "Order not found" });

                // Verify ownership
                if (result.Data.UserId != userId)
                    return Forbid();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order by ID");
                return StatusCode(500, new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Server error: {ex.Message}"
                });
            }
        }

        // ==============================
        // POST: api/order
        // ==============================
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new CreateOrderCommand(userId, dto));

                if (!result.IsSuccess)
                    return BadRequest(new { message = result.Message });

                return Ok(new
                {
                    isSuccess = true,
                    message = "Order created successfully!",
                    data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: api/order/{orderId}/status
        // ==============================
        [HttpGet("{orderId}/status")]
        [Authorize]
        public async Task<IActionResult> GetOrderStatus(string orderId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(orderId))
                    return BadRequest(new { message = "Order ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

                if (!result.IsSuccess || result.Data == null)
                    return NotFound(new { message = "Order not found" });

                // Verify ownership
                if (result.Data.UserId != userId)
                    return Forbid();

                return Ok(new
                {
                    orderId = result.Data.Id,
                    status = result.Data.Status,
                    isPaid = result.Data.IsPaid,
                    totalAmount = result.Data.TotalAmount,
                    createdAt = result.Data.CreatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order status");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}
