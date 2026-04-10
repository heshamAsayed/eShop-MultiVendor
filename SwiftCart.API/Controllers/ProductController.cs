using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Features.Product.Details;
using SwiftCart.Application.Features.Product.GetProductsByCategory;
using SwiftCart.Application.Features.Product.Product;

namespace SwiftCart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IMediator _mediator;

        public ProductController(
            ILogger<ProductController> logger,
            IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        // ==============================
        // GET: api/product
        // ==============================
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var result = await _mediator.Send(new ProductQuery());

                if (!result.IsSuccess || result.Data == null)
                    return NotFound(new { message = "No products found." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                return StatusCode(500, new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Server error: {ex.Message}"
                });
            }
        }

        // ==============================
        // GET: api/product/{id}
        // ==============================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest(new { message = "Product ID is required." });

                var result = await _mediator.Send(new DetailsQuery(id));

                if (!result.IsSuccess || result.Data == null)
                    return NotFound(new { message = $"Product with ID {id} not found." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by ID");
                return StatusCode(500, new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Server error: {ex.Message}"
                });
            }
        }

        // ==============================
        // GET: api/product/category/{categoryName}
        // ==============================
        [HttpGet("category/{categoryName}")]
        public async Task<IActionResult> GetProductsByCategory(string categoryName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(categoryName))
                    return BadRequest(new { message = "Category name is required." });

                var result = await _mediator.Send(new GetProductsByCategoryQuery(categoryName));

                if (!result.IsSuccess || result.Data == null)
                    return NotFound(new { message = $"No products found in category: {categoryName}" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products by category");
                return StatusCode(500, new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Server error: {ex.Message}"
                });
            }
        }

        // ==============================
        // GET: api/product/search
        // ==============================
        [HttpGet("search/")]
        public async Task<IActionResult> SearchProducts([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return BadRequest(new { message = "Search keyword is required." });

                var result = await _mediator.Send(new ProductQuery());

                if (!result.IsSuccess || result.Data == null)
                    return NotFound(new { message = "No products found." });

                // Simple search implementation
                var filtered = result.Data
                    .Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                                p.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (!filtered.Any())
                    return NotFound(new { message = $"No products found matching '{keyword}'." });

                return Ok(new ServiceResponse<List<GetProduct>>
                {
                    IsSuccess = true,
                    Message = "Products found successfully",
                    Data = filtered
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products");
                return StatusCode(500, new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Server error: {ex.Message}"
                });
            }
        }
    }
}
