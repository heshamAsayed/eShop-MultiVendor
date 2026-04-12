using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.API.Models;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Features.Category.GetCategories;
using SwiftCart.Application.Features.Product.AddProduct;
using SwiftCart.Application.Features.Product.DeleteProduct;
using SwiftCart.Application.Features.Product.Details;
using SwiftCart.Application.Features.Product.GetProductsByCategory;
using SwiftCart.Application.Features.Product.PostEditProduct;
using SwiftCart.Application.Features.Product.Product;

namespace SwiftCart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public HomeController(
            ILogger<HomeController> logger,
            IMediator mediator,
            IMapper mapper)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        // GET: api/home
        // Returns categories and featured products with product counts
        [HttpGet]
        public async Task<IActionResult> GetHome()
        {
            try
            {
                var categories = await _mediator.Send(new GetCategoriesQuery());
                if (categories.Data == null || !categories.IsSuccess)
                    return NotFound(ApiResponse<object>.Fail("No categories found"));

                var products = await _mediator.Send(new ProductQuery());
                if (products.Data == null || !products.IsSuccess)
                    return NotFound(ApiResponse<object>.Fail("No products found"));

                var productList = products.Data.ToList();

                // Calculate product counts per category
                var productCounts = productList
                    .Where(p => !string.IsNullOrWhiteSpace(p.CategoryId))
                    .GroupBy(p => p.CategoryId)
                    .ToDictionary(g => g.Key!, g => g.Count());

                var response = new
                {
                    categories = categories.Data,
                    products = products.Data,
                    categoryCounts = productCounts
                };

                return Ok(ApiResponse<object>.SuccessResponse(response, "Home data retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"[ERROR] GetHome: {ex.Message}");
                return StatusCode(500, ApiResponse<object>.Fail($"Server error: {ex.Message}"));
            }
        }

        // GET: api/home/products?page=1&pageSize=10
        [HttpGet("products")]
        public async Task<IActionResult> GetAllProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _mediator.Send(new ProductQuery());

                if (!result.IsSuccess)
                    return NotFound(ApiResponse<object>.Fail("No products found"));

                var data = _mapper.Map<List<GetProduct>>(result.Data);

                return Ok(ApiResponse<object>.SuccessResponse(data, "Products retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"[ERROR] GetAllProducts: {ex.Message}");
                return StatusCode(500, ApiResponse<object>.Fail($"Server error: {ex.Message}"));
            }
        }

        // GET: api/home/products/{id}
        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            try
            {
                var result = await _mediator.Send(new DetailsQuery(id));

                if (!result.IsSuccess)
                    return NotFound(ApiResponse<object>.Fail("Product not found"));

                var product = _mapper.Map<GetProduct>(result.Data);

                return Ok(ApiResponse<object>.SuccessResponse(product, "Product retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"[ERROR] GetProductById: {ex.Message}");
                return StatusCode(500, ApiResponse<object>.Fail($"Server error: {ex.Message}"));
            }
        }

        // GET: api/home/category/{categoryName}
        [HttpGet("category/{categoryName}")]
        public async Task<IActionResult> GetByCategory(string categoryName)
        {
            try
            {
                var result = await _mediator.Send(new GetProductsByCategoryQuery(categoryName));

                if (!result.IsSuccess)
                    return NotFound(ApiResponse<object>.Fail("No products found in this category"));

                var data = _mapper.Map<List<GetProduct>>(result.Data);

                return Ok(ApiResponse<object>.SuccessResponse(data, "Category products retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"[ERROR] GetByCategory: {ex.Message}");
                return StatusCode(500, ApiResponse<object>.Fail($"Server error: {ex.Message}"));
            }
        }

        // POST: api/home/products
        [HttpPost("products")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProduct dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponse<object>.Fail("Invalid data"));

                var result = await _mediator.Send(new AddProductCommand(dto));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail(result.Message));

                return CreatedAtAction(nameof(GetProductById),
                    new { id = result.Data.Id },
                    ApiResponse<object>.SuccessResponse(result.Data, "Product created successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"[ERROR] CreateProduct: {ex.Message}");
                return StatusCode(500, ApiResponse<object>.Fail($"Server error: {ex.Message}"));
            }
        }

        // PUT: api/home/products/{id}
        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(string id, [FromBody] UpdateProduct dto)
        {
            try
            {
                if (id != dto.Id)
                    return BadRequest(ApiResponse<object>.Fail("ID mismatch"));

                var result = await _mediator.Send(new PostEditProductCommand(dto));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail(result.Message));

                return Ok(ApiResponse<object>.SuccessResponse(null, "Product updated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"[ERROR] UpdateProduct: {ex.Message}");
                return StatusCode(500, ApiResponse<object>.Fail($"Server error: {ex.Message}"));
            }
        }

        // DELETE: api/home/products/{id}
        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            try
            {
                var result = await _mediator.Send(new DeleteProductCommand(id));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail(result.Message));

                return Ok(ApiResponse<object>.SuccessResponse(null, "Product deleted successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"[ERROR] DeleteProduct: {ex.Message}");
                return StatusCode(500, ApiResponse<object>.Fail($"Server error: {ex.Message}"));
            }
        }
    }
}