using AutoMapper;
using eShop.Application.DTOs.Product;
using eShop.Application.Features.Category.GetCategories;
using eShop.Application.Features.Product.AddProduct;
using eShop.Application.Features.Product.DeleteProduct;
using eShop.Application.Features.Product.GetEditProduct;
using eShop.Application.Features.Product.PostEditProduct;
using eShop.Application.Features.Vendor.GetVendorProfileByUser;
using eShop.Models.Category;
using eShop.Models.Product;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eShop.Controllers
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


        // Display form for editing product
        [HttpGet]
        public async Task<IActionResult> EditProduct(string id)
        {
            var result = await _mediator.Send(new GetEditProductQuery(id));

            if (!result.IsSuccess || result.Data == null)
                return NotFound();

            var model = _mapper.Map<EditProduct>(result.Data);
            return View(model);
        }

        // Update product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(EditProduct model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _mediator.Send(new PostEditProductCommand(_mapper.Map<UpdateProduct>(model)));

                if (result.IsSuccess)
                {
                    TempData["Success"] = "Product updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", result.Message ?? "Failed to update product.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating product");
                ModelState.AddModelError("", "An unexpected error occurred.");
            }

            return View(model);
        }

        // Delete product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            try
            {
                var result = await _mediator.Send(new DeleteProductCommand(id));

                if (result.IsSuccess)
                    TempData["Success"] = "Product deleted successfully!";
                else
                    TempData["Error"] = result.Message ?? "Failed to delete product.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting product");
                TempData["Error"] = "An error occurred while deleting the product.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
