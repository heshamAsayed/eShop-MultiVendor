using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Models.Carts;
using SwiftCart.Models.Product;

namespace SwiftCart.Controllers
{
    public class CartController(
        IMapper _mapper,
        IMediator _mediator,
        IUserService _userService,
        ICartService _cartService,
        SignInManager<ApplicationUser> _signInManager
        ) : Controller
    {
        private async Task<GetUser?> GetCurrentuser()
        {
            if (!User.Identity!.IsAuthenticated)
                return null;

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            Console.WriteLine($"[DEBUG] userId from claims = '{userId}'");
            Console.WriteLine($"[DEBUG] IsAuthenticated = {User.Identity.IsAuthenticated}");

            if (string.IsNullOrEmpty(userId))
                return null;

            var result = await _userService.GetUserByIdAsync(userId);

            Console.WriteLine($"[DEBUG] GetUserById IsSuccess = {result.IsSuccess}");

            return result.IsSuccess ? result.Data : null;
        }
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentuser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var cartItems = await _cartService.GetCartItems(user.Id.ToString());

            if (!cartItems.IsSuccess || cartItems.Data == null)
                return View(new GetCartModel());

            var cartModel = new GetCartModel
            {
                Items = _mapper.Map<List<GetCartItemModel>>(cartItems.Data),
                TotalPrice = cartItems.Data.Sum(x => x.TotalPrice)
            };

            return View(cartModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Json(new { count = 0 });

            var cartItems = await _cartService.GetCartItems(userId);
            int count = cartItems.IsSuccess && cartItems.Data != null 
                ? cartItems.Data.Sum(i => i.Quantity) 
                : 0;

            return Json(new { count });
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] AddToCartRequest request)
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                    return Json(new { isSuccess = false, message = "Please login first." });

                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Invalid user session." });

                var result = await _cartService.AddProduct(userId, request.ProductId, request.Quantity);
                return Json(new { isSuccess = result.IsSuccess, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { isSuccess = false, message = "Error adding to cart." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(string itemId, int quantity, string change)
        {
            try
            {
                if (quantity <= 0 && change != "minus")
                    return Json(new { isSuccess = false, message = "Invalid quantity." });

                var result = await _cartService.UpdateItemQuantity(itemId, quantity);
                return Json(new { isSuccess = result.IsSuccess, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { isSuccess = false, message = "Error updating quantity." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(string itemId)
        {
            try
            {
                var result = await _cartService.RemoveItem(itemId);
                return Json(new { isSuccess = result.IsSuccess, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { isSuccess = false, message = "Error removing item." });
            }
        }
    }

    public class AddToCartRequest
    {
        public string ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
