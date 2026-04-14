using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.Carts;
using eShop.Application.Features.Cart.AddToCart;
using eShop.Application.Features.Cart.ClearCart;
using eShop.Application.Features.Cart.GetCart;
using eShop.Application.Features.Cart.GetCartCount;
using eShop.Application.Features.Cart.RemoveFromCart;
using eShop.Application.Services.Interfaces.CartServices;
using eShop.Application.DTOs.Product;
using System.Security.Claims;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ICartService _cartService;
        private readonly ILogger<CartController> _logger;

        public CartController(
            IMapper mapper,
            IMediator mediator,
            ICartService cartService,
            ILogger<CartController> logger)
        {
            _mapper = mapper;
            _mediator = mediator;
            _cartService = cartService;
            _logger = logger;
        }

        private string? GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // GET: api/cart
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetCartQuery(userId));

            if (!result.IsSuccess)
                return Ok(ApiResponse<GetCartDto>.SuccessResponse(new GetCartDto(), "Cart is empty"));

            var model = _mapper.Map<GetCartDto>(result.Data);
            return Ok(ApiResponse<GetCartDto>.SuccessResponse(model, "Cart retrieved successfully"));
        }

        // GET: api/cart/partial
        [HttpGet("partial")]
        public async Task<IActionResult> GetCartPartial()
        {
            return await Index();
        }

        // POST: api/cart/add
        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromBody] GetProduct product)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var result = await _mediator.Send(new AddToCartCommand(userId, product.Id));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail("Item can't be added"));

                return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Item Added Successfully!"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product to cart");
                return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
            }
        }

        // DELETE: api/cart/remove
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveProduct([FromBody] RemoveCartItemRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var result = await _mediator.Send(new RemoveFromCartCommand(userId, request.ProductId));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail("Item can't be removed"));

                return Ok(ApiResponse<object>.SuccessResponse(null, "Item Removed Successfully!"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing product from cart");
                return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
            }
        }

        // DELETE: api/cart/clear
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var result = await _mediator.Send(new ClearCartCommand(userId));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail("Cart can't be cleared"));

                return Ok(ApiResponse<object>.SuccessResponse(null, "Cart Cleared Successfully!"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cart");
                return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
            }
        }

        // GET: api/cart/count
        [HttpGet("count")]
        public async Task<IActionResult> GetCartCount()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Ok(new { count = 0 });

            var result = await _mediator.Send(new GetCartCountQuery(userId));

            return Ok(new { count = result.IsSuccess ? result.Data : 0 });
        }

        // PUT: api/cart/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateCartItemDto cartItemDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var userCartResponse = await _cartService.GetCartItems(userId);
                if (!userCartResponse.IsSuccess || userCartResponse.Data == null)
                    return NotFound(ApiResponse<object>.Fail("Cart not found"));

                var citem = userCartResponse.Data.FirstOrDefault(item => item.ProductId == cartItemDto.CartItemId);
                if (citem == null)
                    return NotFound(ApiResponse<object>.Fail("Item not found in cart"));

                int diff = cartItemDto.Quantity - citem.Quantity;
                if (diff == 0)
                    return Ok(ApiResponse<object>.SuccessResponse(new { newCount = citem.Quantity }, "No change needed"));

                var mappedDto = _mapper.Map<GetCartItemDto>(citem);

                if (diff < 0)
                    await _cartService.DecreaseQunatity(Math.Abs(diff), mappedDto);
                else
                    await _cartService.IncreaseQunatity(diff, mappedDto);

                return Ok(ApiResponse<object>.SuccessResponse(new { newCount = cartItemDto.Quantity }, "Quantity updated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cart quantity");
                return StatusCode(500, ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}
