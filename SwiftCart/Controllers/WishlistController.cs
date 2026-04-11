using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Application.Features.Wishlist.AddToWishlist;
using SwiftCart.Application.Features.Wishlist.AddToWishlistWithStockCheck;
using SwiftCart.Application.Features.Wishlist.CheckProduct;
using SwiftCart.Application.Features.Wishlist.GetWishlist;
using SwiftCart.Application.Features.Wishlist.RemoveFromWishlist;
using SwiftCart.Models.WishLists;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    public class WishlistController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public WishlistController(IMapper mapper, IMediator mediator)
        {
            this._mapper = mapper;
            this._mediator = mediator;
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
        // GET: /Wishlist/Index
        // ==============================
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var result = await _mediator.Send(new GetWishlistQuery(userId));

            if (!result.IsSuccess)
                return View(new GetWishlistModel());

            var model = _mapper.Map<IEnumerable<GetWishlistProductModel>>(result.Data);
            return View(new GetWishlistModel
            {
                Products = model?.ToList() ?? new List<GetWishlistProductModel>(),
                IsAvailable = model != null && model.Any()
            }
            );
        }

        // ==============================
        // POST: /Wishlist/AddProduct
        // ==============================
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] AddWishlistProductModel request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.ProductId))
                    return Json(new { isSuccess = false, message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first." });

                var appRequest = _mapper.Map<AddWishlistProductRequest>(request);
                var result = await _mediator.Send(new AddToWishlistCommand(userId, appRequest.ProductId));

                return Json(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.IsSuccess ? "Added to Wishlist Successfully!" : "Can't add to wishlist"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] AddProduct: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // POST: /Wishlist/RemoveProduct
        // ==============================
        [HttpPost]
        public async Task<IActionResult> RemoveProduct([FromBody] RemoveWishlistProductModel request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.ProductId))
                    return Json(new { isSuccess = false, message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first." });

                var appRequest = _mapper.Map<AddWishlistProductRequest>(request);
                var result = await _mediator.Send(new RemoveFromWishlistCommand(userId, appRequest.ProductId));

                return Json(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.IsSuccess ? "Removed from Wishlist Successfully!" : "Can't remove from wishlist"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] RemoveProduct: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: /Wishlist/Check/{productId}
        // ==============================
        [HttpGet]
        public async Task<IActionResult> CheckProduct(string productId)
        {
            try
            {
                if (string.IsNullOrEmpty(productId))
                    return Json(new { inWishlist = false });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { inWishlist = false });

                var result = await _mediator.Send(new CheckProductInWishlistQuery(userId, productId));

                if (!result.IsSuccess)
                    return Json(new { inWishlist = false });

                return Json(new { inWishlist = result.Data });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CheckProduct: {ex.Message}");
                return Json(new { inWishlist = false });
            }
        }

        // ==============================
        // GET: /Wishlist/Count
        // ==============================
        [HttpGet]
        public async Task<IActionResult> GetWishlistCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { count = 0 });

                var result = await _mediator.Send(new GetWishlistQuery(userId));

                if (!result.IsSuccess)
                    return Json(new { count = 0 });

                var count = result.Data?.Count() ?? 0;
                return Json(new { count });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetWishlistCount: {ex.Message}");
                return Json(new { count = 0 });
            }
        }

        // ============================================================
        // POST: /Wishlist/AddToWishlistWhenOutOfStock
        // ✅ NEW FEATURE: يقبل الإضافة فقط لو Product.Stock == 0
        // لو الـ Stock > 0 يرجع رسالة "المنتج متاح، أضفه للكارت"
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> AddToWishlistWhenOutOfStock([FromBody] AddWishlistProductModel request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.ProductId))
                    return Json(new { isSuccess = false, message = "Product ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first." });

                var result = await _mediator.Send(
                    new AddToWishlistWithStockCheckCommand(userId, request.ProductId));

                return Json(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] AddToWishlistWhenOutOfStock: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}
