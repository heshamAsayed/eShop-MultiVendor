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
            if (user == null) RedirectToAction("Login", "Account");
            if (user == null)
                return View(new GetCartModel());
            var cartItems = await _cartService.GetCartItems(user.Id.ToString());

            return View(_mapper.Map<GetCartModel>(cartItems.Data) ?? new GetCartModel());
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] GetProducts product)
        {
            try
            {
                var user = await GetCurrentuser();
                if (user == null)
                    return Json(new { isSuccess = false, message = "Please login first." });

                var cartResult = await _cartService.AddItem(
                    _mapper.Map<GetProduct>(product),
                    user  // ✅ مباشرة بدون mapper لأنه GetUser فعلاً
                );

                return Json(new
                {
                    isSuccess = cartResult.IsSuccess,
                    message = cartResult.IsSuccess ? "Item Added Successfully!" : "Item can't be added"
                });
            }
            catch (Exception ex)
            {
                // ✅ بدل ما يرجع HTML error page - يرجع JSON
                Console.WriteLine($"[ERROR] AddProduct: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}
