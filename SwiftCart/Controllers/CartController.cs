using AutoMapper;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.Features.Cart.AddToCart;
using SwiftCart.Application.Features.Cart.ClearCart;
using SwiftCart.Application.Features.Cart.GetCart;
using SwiftCart.Application.Features.Cart.GetCartCount;
using SwiftCart.Application.Features.Cart.RemoveFromCart;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Models.Carts;
using SwiftCart.Models.Product;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    public class CartController(
        IMapper mapper,
        IMediator mediator,
        SignInManager<ApplicationUser> signInManager,
        ICartService _cartService
        ) : Controller
    {
        private readonly IMapper _mapper = mapper;
        private readonly IMediator _mediator = mediator;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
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
        // GET: /Cart/Index
        // ==============================
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var result = await _mediator.Send(new GetCartQuery(userId));

            if (!result.IsSuccess)
                return View(new GetCartModel());

            return View(_mapper.Map<GetCartModel>(result.Data) ?? new GetCartModel());
        }

        // ==============================
        // GET: /Cart/GetCartPartial
        // Returns partial view of cart items for AJAX refresh
        // ==============================
        [HttpGet]
        public async Task<IActionResult> GetCartPartial()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return PartialView("_CartItemsPartial", new GetCartModel());

            var result = await _mediator.Send(new GetCartQuery(userId));
            if (!result.IsSuccess)
                return PartialView("_CartItemsPartial", new GetCartModel());

            var model = _mapper.Map<GetCartModel>(result.Data) ?? new GetCartModel();
            return PartialView("_CartItemsPartial", model);
        }

        // ==============================
        // POST: /Cart/AddProduct
        // ==============================
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] GetProducts product)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first." });

                var result = await _mediator.Send(new AddToCartCommand(userId, product.Id));

                // Return updated cart DTO so frontend can refresh UI/count
                return Json(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.IsSuccess ? "Item Added Successfully!" : "Item can't be added",
                    cart = result.IsSuccess ? result.Data : null
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] AddProduct: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // POST: /Cart/RemoveProduct
        // ==============================
        [HttpPost]
        public async Task<IActionResult> RemoveProduct([FromBody] RemoveCartItemModel request)
        {
            // RemoveCartItemModel request = new RemoveCartItemModel { ProductId = productId };
            try
            {
                if (string.IsNullOrEmpty(request?.ProductId))
                    return Json(new { isSuccess = false, message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first." });

                var appRequest = _mapper.Map<RemoveCartItemRequest>(request);
                var result = await _mediator.Send(new RemoveFromCartCommand(userId, appRequest.ProductId));

                return Json(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.IsSuccess ? "Item Removed Successfully!" : "Item can't be removed"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] RemoveProduct: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // POST: /Cart/ClearCart
        // ==============================
        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first." });

                var result = await _mediator.Send(new ClearCartCommand(userId));

                return Json(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.IsSuccess ? "Cart Cleared Successfully!" : "Cart can't be cleared"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ClearCart: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: /Cart/Count
        // ==============================
        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { count = 0 });

                var result = await _mediator.Send(new GetCartCountQuery(userId));

                if (!result.IsSuccess)
                    return Json(new { count = 0 });

                return Json(new { count = result.Data });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetCartCount: {ex.Message}");
                return Json(new { count = 0 });
            }
        }


        // ==============================
        // POST: /Cart/UpdateProduct
        // ==============================
        [HttpPost]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateCartItemModel CartItemDto)
        {
            try 
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { success = false, message = "Please login first." });

                if (CartItemDto == null)
                    return Json(new { success = false, message = "Invalid Data" });

                var userCartResponse = await _cartService.GetCartItems(userId);
                if (!userCartResponse.IsSuccess || userCartResponse.Data == null)
                    return Json(new { success = false, message = "Cart not found" });

                var citem = userCartResponse.Data.FirstOrDefault(item => item.ProductId == CartItemDto.CartItemId);
                if (citem == null)
                    return Json(new { success = false, message = "Item not found in cart" });

                int diff = CartItemDto.Quantity - citem.Quantity;
                if (diff == 0)
                    return Json(new { success = true, newCount = citem.Quantity });

                var mappedDto = new GetCartItemDto 
                { 
                    Id = citem.Id,
                    CartId = citem.CartId,
                    ProductId = citem.ProductId,
                    Quantity = citem.Quantity,
                    ProductName = citem.ProductName,
                    ProductImage = citem.ProductImage,
                    ProductPrice = citem.ProductPrice,
                    TotalPrice = citem.TotalPrice
                };

                if (diff < 0)
                    await _cartService.DecreaseQunatity(Math.Abs(diff), mappedDto);
                else
                    await _cartService.IncreaseQunatity(diff, mappedDto);

                return Json(new { success = true, newCount = CartItemDto.Quantity });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
       
       }
}