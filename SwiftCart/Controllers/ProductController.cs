using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Features.Product.AddProduct;
using SwiftCart.Application.Features.Product.DeleteProduct;
using SwiftCart.Application.Features.Product.Details;
using SwiftCart.Application.Features.Product.GetEditProduct;
using SwiftCart.Application.Features.Product.GetProductsByCategory;
using SwiftCart.Application.Features.Product.PostEditProduct;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Application.Services.Interfaces.Reviews;
using SwiftCart.Models.Product;
using SwiftCart.Models.Reviews;

namespace SwiftCart.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly IReviewService _reviewService;
        private readonly IProductSearchService _productSearchService;

        public ProductController(
            ILogger<ProductController> logger,
            IMediator mediator,
            IReviewService reviewService,
            IMapper mapper,
            IProductSearchService productSearchService)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
            _reviewService = reviewService;
            _productSearchService = productSearchService;
        }

        // Get all products with search and filtering
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] ProductSearchQuery query)
        {
            var result = await _productSearchService.SearchProductsAsync(query);
            return View(result);
        }

        // Get products by category name
        [HttpGet]
        public async Task<IActionResult> GetProductsByCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return BadRequest("Category name is required.");

            var result = await _mediator.Send(new GetProductsByCategoryQuery(categoryName));

            if (!result.IsSuccess || result.Data == null || !result.Data.Any())
            {
                TempData["Error"] = $"No products found in category: {categoryName}";
                return RedirectToAction(nameof(Index));
            }

            var catId = result.Data.First().CategoryId;
            return RedirectToAction(nameof(Index), new { CategoryId = catId });
        }

        // Get product details by id
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var result = await _mediator.Send(new DetailsQuery(id));

            if (!result.IsSuccess || result.Data == null)
                return NotFound($"Product with ID {id} not found.");

            var product = _mapper.Map<GetProducts>(result.Data);
            var reviewsResult = await _reviewService.GetProductReviewsAsync(product.Id);
            if (reviewsResult.IsSuccess && reviewsResult.Data != null)
            {
                product.Reviews = _mapper.Map<List<GetReviewModel>>(reviewsResult.Data);
            }
            else
            {
                _logger.LogWarning("Failed to retrieve reviews for product ID {ProductId}: {ErrorMessage}", product.Id, reviewsResult.Message);
                product.Reviews = new List<GetReviewModel>();
            }
            return View(product);
        }

        // Display form for adding new product
        [HttpGet]
        public IActionResult AddProduct() => View(new AddProduct());

        // Create new product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(AddProduct model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _mediator.Send(new AddProductCommand(_mapper.Map<CreateProduct>(model)));

                if (result.IsSuccess)
                {
                    TempData["Success"] = "Product added successfully!";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", result.Message ?? "Failed to add product.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding new product");
                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            }

            return View(model);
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