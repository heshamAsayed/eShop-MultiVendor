using AutoMapper;
using eShop.API.Models;
using eShop.Application.DTOs.Product;
using eShop.Application.Features.Product.Details;
using eShop.Application.Features.Product.GetProductsByCategory;
using eShop.Application.Services.Interfaces;
using eShop.Application.Services.Interfaces.Reviews;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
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

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] ProductSearchQuery query)
        {
            var result = await _productSearchService.SearchProductsAsync(query);
            return Ok(ApiResponse<object>.SuccessResponse(result, "Products retrieved successfully"));
        }

        [HttpGet("category")]
        public async Task<IActionResult> GetProductsByCategory([FromQuery] string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return BadRequest(ApiResponse<object>.Fail("Category name is required."));

            var result = await _mediator.Send(new GetProductsByCategoryQuery(categoryName));

            if (!result.IsSuccess || result.Data == null || !result.Data.Any())
                return NotFound(ApiResponse<object>.Fail($"No products found in category: {categoryName}"));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Category products retrieved successfully"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(string id)
        {
            var result = await _mediator.Send(new DetailsQuery(id));
            if (!result.IsSuccess || result.Data == null)
                return NotFound(ApiResponse<object>.Fail($"Product with ID {id} not found."));

            var product = _mapper.Map<GetProduct>(result.Data);
            var reviewsResult = await _reviewService.GetProductReviewsAsync(product.Id);
            if (reviewsResult.IsSuccess && reviewsResult.Data != null)
            {
                product.Reviews = _mapper.Map<List<GetReviewDto>>(reviewsResult.Data);
            }
            else
            {
                _logger.LogWarning("Failed to retrieve reviews for product ID {ProductId}: {ErrorMessage}", product.Id, reviewsResult.Message);
                product.Reviews = new List<GetReviewDto>();
            }

            return Ok(ApiResponse<object>.SuccessResponse(product, "Product details retrieved successfully"));
        }

    }
}
