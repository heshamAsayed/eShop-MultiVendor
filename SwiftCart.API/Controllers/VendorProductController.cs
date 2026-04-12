using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.API.Models;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Features.Category.GetCategories;
using SwiftCart.Application.Features.Product.AddProduct;
using SwiftCart.Application.Features.Vendor.GetVendorProfileByUser;
using System.Security.Claims;

namespace SwiftCart.API.Controllers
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

        // GET: api/vendorproduct/categories
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _mediator.Send(new GetCategoriesQuery());
            return Ok(ApiResponse<object>.SuccessResponse(categories.Data, "Categories retrieved"));
        }
    }
}