using AutoMapper;
using eShop.API.Models;
using eShop.Application.DTOs.Product;
using eShop.Application.Features.Category.GetCategories;
using eShop.Application.Features.Product.AddProduct;
using eShop.Application.Features.Product.DeleteProduct;
using eShop.Application.Features.Product.GetEditProduct;
using eShop.Application.Features.Product.PostEditProduct;
using eShop.Application.Features.Vendor.GetVendorProfileByUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VendorProductController : ControllerBase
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

        private string? GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // POST: api/vendorproduct/add
        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromBody] CreateProduct model)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var vendorResult = await _mediator.Send(new GetVendorProfileByUserQuery(userId));
            if (!vendorResult.IsSuccess)
                return Forbid();

            try
            {
                model.SellerId = userId;
                var result = await _mediator.Send(new AddProductCommand(model));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to add product"));

                return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Product added successfully!"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding product: {ex.Message}");
                return StatusCode(500, ApiResponse<object>.Fail("An error occurred."));
            }
        }

        // GET: api/vendorproduct/add
        [HttpGet("add")]
        public async Task<IActionResult> AddProduct()
        {
            var categories = await _mediator.Send(new GetCategoriesQuery());
            return Ok(ApiResponse<object>.SuccessResponse(categories.Data, "Categories retrieved"));
        }

        // POST: api/vendorproduct/add-review
        [HttpPost("add-review")]
        public IActionResult AddReview([FromBody] string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                return BadRequest(ApiResponse<object>.Fail("Product ID is required"));

            return Ok(ApiResponse<object>.SuccessResponse(
                new { productId },
                "Review added successfully!"));
        }


        [HttpGet("edit/{id}")]
        public async Task<IActionResult> EditProduct(string id)
        {
            var result = await _mediator.Send(new GetEditProductQuery(id));
            if (!result.IsSuccess || result.Data == null)
                return NotFound(ApiResponse<object>.Fail("Product not found"));

            var model = _mapper.Map<UpdateProduct>(result.Data);
            return Ok(ApiResponse<object>.SuccessResponse(model, "Product edit data loaded successfully"));
        }

        [HttpPut]
        public async Task<IActionResult> EditProduct([FromBody] UpdateProduct model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Invalid product data"));

            try
            {
                var result = await _mediator.Send(new PostEditProductCommand(model));

                if (result.IsSuccess)
                    return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Product updated successfully!"));

                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to update product."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating product");
                return StatusCode(500, ApiResponse<object>.Fail("An unexpected error occurred."));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            try
            {
                var result = await _mediator.Send(new DeleteProductCommand(id));

                if (result.IsSuccess)
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Product deleted successfully!"));

                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to delete product."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting product");
                return StatusCode(500, ApiResponse<object>.Fail("An error occurred while deleting the product."));
            }
        }
    }
}
