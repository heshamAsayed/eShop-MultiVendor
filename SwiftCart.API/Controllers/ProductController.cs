using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.API.Models;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Features.Product.GetProductsByCategory;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Application.Services.Interfaces.Reviews;

namespace SwiftCart.API.Controllers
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

        // GET: api/product
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] ProductSearchQuery query)
        {
            var result = await _productSearchService.SearchProductsAsync(query);
            return Ok(ApiResponse<object>.SuccessResponse(result, "Products retrieved successfully"));
        }

        // GET: api/product/category/{categoryName}
        [HttpGet("category/{categoryName}")]
        public async Task<IActionResult> GetProductsByCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return BadRequest(ApiResponse<object>.Fail("Category name is required."));

            var result = await _mediator.Send(new GetProductsByCategoryQuery(categoryName));

            if (!result.IsSuccess || result.Data == null || !result.Data.Any())
                return NotFound(ApiResponse<object>.Fail($"No products found in category: {categoryName}"));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Category products retrieved successfully"));
        }

        //// GET: api/product/{id}
        //[HttpGet("{id}")]
        //public async Task<IActionResult> Details(string id)
        //{
        //    var result = await _mediator.Send(new DetailsQuery(id));

        //    if (!result.IsSuccess || result.Data == null)
        //        return NotFound(ApiResponse<object>.Fail($"Product with ID {id} not found."));

        //    var productDto = _mapper.Map<GetProduct>(result.Data);
        //    var reviewsResult = await _reviewService.GetProductReviewsAsync(productDto.Id);

        //    if (reviewsResult.IsSuccess && reviewsResult.Data != null)
        //        productDto.Reviews = _mapper.Map<List<GetReviewDto>>(reviewsResult.Data);
        //    else
        //        productDto.Reviews = new List<GetReviewDto>();

        //    return Ok(ApiResponse<GetProduct>.SuccessResponse(productDto, "Product details retrieved successfully"));
        //}

        //// POST: api/product
        //[HttpPost]
        //public async Task<IActionResult> AddProduct([FromBody] CreateProduct model)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ApiResponse<object>.Fail("Invalid product data"));

        //    try
        //    {
        //        var result = await _mediator.Send(new AddProductCommand(_mapper.Map<CreateProduct>(model)));

        //        if (result.IsSuccess)
        //            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Product added successfully!"));

        //        return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to add product."));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while adding new product");
        //        return StatusCode(500, ApiResponse<object>.Fail("An unexpected error occurred."));
        //    }
        //}

        //// GET: api/product/edit/{id}
        //[HttpGet("edit/{id}")]
        //public async Task<IActionResult> GetEditProduct(string id)
        //{
        //    var result = await _mediator.Send(new GetEditProductQuery(id));

        //    if (!result.IsSuccess || result.Data == null)
        //        return NotFound(ApiResponse<object>.Fail("Product not found"));

        //    var model = _mapper.Map<UpdateProduct>(result.Data);
        //    return Ok(ApiResponse<UpdateProduct>.SuccessResponse(model, "Product data for edit retrieved"));
        //}

        //// PUT: api/product
        //[HttpPut]
        //public async Task<IActionResult> EditProduct([FromBody] UpdateProduct model)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ApiResponse<object>.Fail("Invalid data"));

        //    try
        //    {
        //        var result = await _mediator.Send(new PostEditProductCommand(_mapper.Map<UpdateProduct>(model)));

        //        if (result.IsSuccess)
        //            return Ok(ApiResponse<object>.SuccessResponse(null, "Product updated successfully!"));

        //        return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to update product."));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while updating product");
        //        return StatusCode(500, ApiResponse<object>.Fail("An unexpected error occurred."));
        //    }
        //}

        //// DELETE: api/product/{id}
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteProduct(string id)
        //{
        //    try
        //    {
        //        var result = await _mediator.Send(new DeleteProductCommand(id));

        //        if (result.IsSuccess)
        //            return Ok(ApiResponse<object>.SuccessResponse(null, "Product deleted successfully!"));

        //        return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to delete product."));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while deleting product");
        //        return StatusCode(500, ApiResponse<object>.Fail("An error occurred while deleting the product."));
        //    }
        //}
    }
}