using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Features.Profile.GetOrdersStats;
using SwiftCart.Application.Features.Profile.GetProfileSummary;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Application.Services.Interfaces.Orders;
using System.Security.Claims;

namespace SwiftCart.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ICartService _cartService;
        private readonly IWishlistService _wishlistService;
        private readonly IOrderService _orderService;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            IMapper mapper,
            IMediator mediator,
            ICartService cartService,
            IWishlistService wishlistService,
            IOrderService orderService,
            ILogger<ProfileController> logger)
        {
            _mapper = mapper;
            _mediator = mediator;
            _cartService = cartService;
            _wishlistService = wishlistService;
            _orderService = orderService;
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
        // GET: api/profile/summary
        // ==============================
        [HttpGet("summary")]
        [Authorize]
        public async Task<IActionResult> GetProfileSummary()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetProfileSummaryQuery(userId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile summary");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: api/profile/orders-stats
        // ==============================
        [HttpGet("orders-stats")]
        [Authorize]
        public async Task<IActionResult> GetOrdersStats()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetOrdersStatsQuery(userId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders stats");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: api/profile/cart-count
        // ==============================
        [HttpGet("cart-count")]
        [Authorize]
        public async Task<IActionResult> GetCartCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var countResponse = await _cartService.GetCartItemsCountAsync(userId);

                if (!countResponse.IsSuccess)
                    return BadRequest(new { message = countResponse.Message });

                return Ok(new { cartCount = countResponse.Data });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart count");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: api/profile/wishlist-count
        // ==============================
        [HttpGet("wishlist-count")]
        [Authorize]
        public async Task<IActionResult> GetWishlistCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var wishlistResponse = await _wishlistService.GetWishlistItems(userId);

                if (!wishlistResponse.IsSuccess)
                    return BadRequest(new { message = wishlistResponse.Message });

                var count = wishlistResponse.Data?.Count() ?? 0;

                return Ok(new { wishlistCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting wishlist count");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: api/profile/orders-count
        // ==============================
        [HttpGet("orders-count")]
        [Authorize]
        public async Task<IActionResult> GetOrdersCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var ordersResponse = await _orderService.GetUserOrdersAsync(userId);

                if (!ordersResponse.IsSuccess)
                    return BadRequest(new { message = ordersResponse.Message });

                var count = ordersResponse.Data?.Count() ?? 0;

                return Ok(new { ordersCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders count");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}
