using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.WishLists;
using eShop.Application.Features.Wishlist.AddToWishlist;
using eShop.Application.Features.Wishlist.AddToWishlistWithStockCheck;
using eShop.Application.Features.Wishlist.CheckProduct;
using eShop.Application.Features.Wishlist.GetWishlist;
using eShop.Application.Features.Wishlist.RemoveFromWishlist;
using System.Security.Claims;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public WishlistController(IMapper mapper, IMediator mediator)
        {
            _mapper = mapper;
            _mediator = mediator;
        }

        private string? GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // GET: api/wishlist
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetWishlistQuery(userId));

            if (!result.IsSuccess)
                return Ok(ApiResponse<List<GetWishlistProductDto>>.SuccessResponse(new List<GetWishlistProductDto>(), "Wishlist is empty"));

            var dtos = _mapper.Map<IEnumerable<GetWishlistProductDto>>(result.Data);
            return Ok(ApiResponse<IEnumerable<GetWishlistProductDto>>.SuccessResponse(dtos, "Wishlist retrieved successfully"));
        }

        // POST: api/wishlist/add
        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromBody] CreateWishlistDto request)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new AddToWishlistCommand(userId, request.ProductId));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Could not add to wishlist"));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Added to wishlist successfully"));
        }

        // DELETE: api/wishlist/remove
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveProduct([FromBody] RemoveWishlistProductDto request)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new RemoveFromWishlistCommand(userId, request.ProductId));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Could not remove from wishlist"));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Removed from wishlist successfully"));
        }

        // GET: api/wishlist/check/{productId}
        [HttpGet("check/{productId}")]
        public async Task<IActionResult> CheckProduct(string productId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new CheckProductInWishlistQuery(userId, productId));

            return Ok(ApiResponse<object>.SuccessResponse(new { inWishlist = result.Data }, "Check completed"));
        }

        // GET: api/wishlist/count
        [HttpGet("count")]
        public async Task<IActionResult> GetWishlistCount()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetWishlistQuery(userId));
            var count = result.Data?.Count() ?? 0;

            return Ok(ApiResponse<object>.SuccessResponse(new { count }, "Count retrieved"));
        }

        // POST: api/wishlist/add-out-of-stock
        [HttpPost("add-out-of-stock")]
        public async Task<IActionResult> AddToWishlistWhenOutOfStock([FromBody] AddWishlistProductRequest request)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new AddToWishlistWithStockCheckCommand(userId, request.ProductId));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(null, result.Message));
        }
    }
}
