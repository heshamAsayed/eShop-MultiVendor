using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Features.Cart.AddToCart;
using SwiftCart.Application.Features.Cart.ClearCart;
using SwiftCart.Application.Features.Cart.GetCart;
using SwiftCart.Application.Features.Cart.GetCartCount;
using SwiftCart.Application.Features.Cart.RemoveFromCart;
using System.Security.Claims;

namespace SwiftCart.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ILogger<CartController> _logger;

        public CartController(
            IMapper mapper,
            IMediator mediator,
            ILogger<CartController> logger)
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
        // GET: api/cart
        // ==============================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetCart()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetCartQuery(userId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart");
                return StatusCode(500, new { message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: api/cart/count
        // ==============================
        [HttpGet("count")]
        [Authorize]
        public async Task<IActionResult> GetCartCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetCartCountQuery(userId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(new { count = result.Data });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart count");
                return StatusCode(500, new { message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // POST: api/cart/add
        // ==============================
        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddProduct([FromBody] CreateCartDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto?.ProductId))
                    return BadRequest(new { message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new AddToCartCommand(userId, dto.ProductId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(new
                {
                    isSuccess = true,
                    message = "Item added to cart successfully!",
                    data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product to cart");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // DELETE: api/cart/remove
        // ==============================
        [HttpDelete("remove")]
        [Authorize]
        public async Task<IActionResult> RemoveProduct([FromBody] RemoveCartItemRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.ProductId))
                    return BadRequest(new { message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new RemoveFromCartCommand(userId, request.ProductId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(new
                {
                    isSuccess = true,
                    message = "Item removed from cart successfully!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing product from cart");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // POST: api/cart/clear
        // ==============================
        [HttpPost("clear")]
        [Authorize]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new ClearCartCommand(userId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(new
                {
                    isSuccess = true,
                    message = "Cart cleared successfully!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cart");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}
