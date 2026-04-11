using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Features.Category.GetCategories;
using SwiftCart.Application.Features.Product.AddProduct;
using SwiftCart.Application.Features.Vendor.GetVendorProfileByUser;
using SwiftCart.Models.Category;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    [Authorize]
    public class VendorProductController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<VendorProductController> _logger;

        public VendorProductController(
            IMediator mediator,
            IMapper mapper,
            ILogger<VendorProductController> logger)
        {
            _mediator = mediator;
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
            var vendorResult = await _mediator.Send(new GetVendorProfileByUserQuery(userId));
            if (!vendorResult.IsSuccess)
            {
                TempData["Error"] = "Only vendors can add products. Please become a vendor first.";
                return RedirectToAction("Profile", "Account");
            }

            var categories = await _mediator.Send(new GetCategoriesQuery());
            if (categories.Data == null)
            {
                TempData["Error"] = "Categories are not available right now.";
                return View();
            }

            ViewBag.Categories = _mapper.Map<IList<GetCategories>>(categories.Data.ToList());
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(IFormCollection form)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Check if user is a vendor
            var vendorResult = await _mediator.Send(new GetVendorProfileByUserQuery(userId));
            if (!vendorResult.IsSuccess)
            {
                TempData["Error"] = "Only vendors can add products.";
                return RedirectToAction("Profile", "Account");
            }

            try
            {
                var product = new CreateProduct
                {
                    Name = form["name"].ToString(),
                    Description = form["description"].ToString(),
                    ThumbnailUrl = form["thumbnailUrl"].ToString(),
                    Brand = form["brand"].ToString(),
                    CategoryId = form["categoryId"].ToString(),
                    SellerId = userId,
                    Price = decimal.Parse(form["price"].ToString()),
                    Stock = int.Parse(form["stock"].ToString())
                };

                var result = await _mediator.Send(new AddProductCommand(product));
                if (!result.IsSuccess)
                {
                    TempData["Error"] = result.Message ?? "An error occurred while adding the product";
                    return RedirectToAction("AddProduct");
                }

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
