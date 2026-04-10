using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Application.Features.Wishlist.AddToWishlist;
using SwiftCart.Application.Features.Wishlist.CheckProduct;
using SwiftCart.Application.Features.Wishlist.GetWishlist;
using SwiftCart.Application.Features.Wishlist.RemoveFromWishlist;
using System.Security.Claims;

namespace SwiftCart.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ILogger<WishlistController> _logger;

        public WishlistController(
            IMapper mapper,
            IMediator mediator,
            ILogger<WishlistController> logger)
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
        // GET: api/wishlist
        // ==============================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetWishlist()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetWishlistQuery(userId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(new ServiceResponse<IEnumerable<GetWishlistProductDto>>
                {
                    IsSuccess = true,
                    Message = "Wishlist retrieved successfully",
                    Data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting wishlist");
                return StatusCode(500, new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Server error: {ex.Message}"
                });
            }
        }

        // ==============================
        // POST: api/wishlist/add
        // ==============================
        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddProduct([FromBody] AddWishlistProductRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.ProductId))
                    return BadRequest(new { message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new AddToWishlistCommand(userId, request.ProductId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(new
                {
                    isSuccess = true,
                    message = "Product added to wishlist successfully!",
                    data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product to wishlist");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // DELETE: api/wishlist/remove/{productId}
        // ==============================
        [HttpDelete("remove/{productId}")]
        [Authorize]
        public async Task<IActionResult> RemoveProduct(string productId)
        {
            try
            {
                if (string.IsNullOrEmpty(productId))
                    return BadRequest(new { message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new RemoveFromWishlistCommand(userId, productId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(new
                {
                    isSuccess = true,
                    message = "Product removed from wishlist successfully!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing product from wishlist");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: api/wishlist/check/{productId}
        // ==============================
        [HttpGet("check/{productId}")]
        [Authorize]
        public async Task<IActionResult> CheckProductInWishlist(string productId)
        {
            try
            {
                if (string.IsNullOrEmpty(productId))
                    return BadRequest(new { message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new CheckProductInWishlistQuery(userId, productId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(new
                {
                    isInWishlist = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking product in wishlist");
                return StatusCode(500, new { message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: api/wishlist/count
        // ==============================
        [HttpGet("count")]
        [Authorize]
        public async Task<IActionResult> GetWishlistCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "Please login first" });

                var result = await _mediator.Send(new GetWishlistQuery(userId));

                if (!result.IsSuccess)
                    return BadRequest(result);

                var count = result.Data?.Count() ?? 0;
                return Ok(new { count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting wishlist count");
                return StatusCode(500, new { message = $"Server error: {ex.Message}" });
            }
        }
    }
}
