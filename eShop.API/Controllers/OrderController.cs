using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.Orders;
using eShop.Application.Features.Order.CreateOrder;
using eShop.Application.Features.Order.GetOrderById;
using eShop.Application.Features.Order.GetUserOrders;
using System.Security.Claims;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public OrderController(IMapper mapper, IMediator mediator)
        {
            _mapper = mapper;
            _mediator = mediator;
        }

        private string? GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // GET: api/order
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetUserOrdersQuery(userId));

            if (!result.IsSuccess)
                return Ok(ApiResponse<List<GetOrderDto>>.SuccessResponse(new List<GetOrderDto>(), "No orders found"));

            var model = _mapper.Map<List<GetOrderDto>>(result.Data);
            return Ok(ApiResponse<List<GetOrderDto>>.SuccessResponse(model, "Orders retrieved successfully"));
        }

        // GET: api/order/{orderId}
        [HttpGet("{orderId}")]
        [HttpGet("details/{orderId}")]
        public async Task<IActionResult> Details(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                return BadRequest(ApiResponse<object>.Fail("Order ID is required"));

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

            if (!result.IsSuccess || result.Data == null)
                return NotFound(ApiResponse<object>.Fail("Order not found"));

            if (result.Data.UserId != userId)
                return Forbid();

            var model = _mapper.Map<GetOrderDto>(result.Data);
            return Ok(ApiResponse<GetOrderDto>.SuccessResponse(model, "Order details retrieved successfully"));
        }

        [HttpGet("get-order-details/{orderId}")]
        public Task<IActionResult> GetOrderDetails(string orderId) => Details(orderId);

        // POST: api/order
        [HttpPost]
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Invalid order data"));

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var result = await _mediator.Send(new CreateOrderCommand(userId, model));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to create order"));

                return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Order created successfully!"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail($"Server error: {ex.Message}"));
            }
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return Ok(ApiResponse<object>.SuccessResponse(new CreateOrderDto(), "Create order template"));
        }

        // GET: api/order/status/{orderId}
        [HttpGet("status/{orderId}")]
        public async Task<IActionResult> GetOrderStatus(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                return BadRequest(ApiResponse<object>.Fail("Order ID is required"));

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

            if (!result.IsSuccess || result.Data == null)
                return NotFound(ApiResponse<object>.Fail("Order not found"));

            if (result.Data.UserId != userId)
                return Forbid();

            var statusData = new
            {
                orderId = result.Data.Id,
                status = result.Data.Status,
                isPaid = result.Data.IsPaid,
                totalAmount = result.Data.TotalAmount,
                createdAt = result.Data.CreatedAt
            };

            return Ok(ApiResponse<object>.SuccessResponse(statusData, "Order status retrieved"));
        }
    }
}
