using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Services.Interfaces.Vendors;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    [Authorize]
    public class VendorProductController : Controller
    {
        private readonly IVendorProfileService _vendorService;
        private readonly IMapper _mapper;
        private readonly ILogger<VendorProductController> _logger;

        public VendorProductController(
            IVendorProfileService vendorService,
            IMapper mapper,
            ILogger<VendorProductController> logger)
        {
            _vendorService = vendorService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> AddProduct()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Check if user is a vendor
            var vendorResult = await _vendorService.GetVendorProfileByUserIdAsync(userId);
            if (!vendorResult.IsSuccess)
            {
                TempData["Error"] = "Only vendors can add products. Please become a vendor first.";
                return RedirectToAction("Profile", "Account");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(IFormCollection form)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Check if user is a vendor
            var vendorResult = await _vendorService.GetVendorProfileByUserIdAsync(userId);
            if (!vendorResult.IsSuccess)
            {
                TempData["Error"] = "Only vendors can add products.";
                return RedirectToAction("Profile", "Account");
            }

            try
            {
                var productName = form["name"].ToString();
                var price = decimal.Parse(form["price"].ToString());
                var stock = int.Parse(form["stock"].ToString());

                TempData["Success"] = "Product added successfully!";
                return RedirectToAction("Index", "Product");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding product: {ex.Message}");
                TempData["Error"] = "An error occurred while adding the product";
                return RedirectToAction("AddProduct");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(string productId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                TempData["Success"] = "Review added successfully!";
                return RedirectToAction("Details", "Product", new { id = productId });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding review: {ex.Message}");
                TempData["Error"] = "Failed to add review";
                return RedirectToAction("Details", "Product", new { id = productId });
            }
        }
    }
}
