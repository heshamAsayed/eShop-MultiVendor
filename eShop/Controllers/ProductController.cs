using AutoMapper;
using eShop.Application.DTOs.Product;
using eShop.Application.Features.Product.Details;
using eShop.Application.Features.Product.GetProductsByCategory;
using eShop.Application.Services.Interfaces;
using eShop.Application.Services.Interfaces.Reviews;
using eShop.Models.Product;
using eShop.Models.Reviews;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace eShop.Controllers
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
    }
}