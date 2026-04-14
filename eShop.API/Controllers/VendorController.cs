using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.Identity.Vendor;
using eShop.Application.DTOs.Vendor;
using eShop.Application.Features.Vendor.BecomeVendor;
using eShop.Application.Services.Interfaces;
using eShop.Application.Services.Interfaces.Orders;
using eShop.Application.Services.Interfaces.Vendors;
using System.Security.Claims;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VendorController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IVendorProfileService _vendorProfileService;

        public VendorController(
            IMediator mediator,
            IMapper mapper,
            IProductService productService,
            IOrderService orderService,
            IVendorProfileService vendorProfileService)
        {
            _mediator = mediator;
            _mapper = mapper;
            _productService = productService;
            _orderService = orderService;
            _vendorProfileService = vendorProfileService;
        }

        private string? GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // GET: api/vendor/dashboard
        [HttpGet("dashboard")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var profileResult = await _vendorProfileService.GetVendorProfileByUserIdAsync(userId);
            if (!profileResult.IsSuccess || profileResult.Data == null)
                return BadRequest(ApiResponse<object>.Fail("You are not registered as a vendor."));

            var profile = profileResult.Data;
            if (!profile.IsApproved)
                return Ok(ApiResponse<object>.SuccessResponse(new { status = "Pending/Rejected" }, "Vendor application status."));

            var productsResp = await _productService.GetVendorProductsAsync(userId);
            var ordersResp = await _orderService.GetVendorOrdersAsync(userId);

            var dashboardData = new VendorDashboardDataDto
            {
                StoreName = profile.StoreName,
                JoinedAt = profile.JoinedAt,
                Products = productsResp.Data?.ToList() ?? new List<VendorProductRowDto>(),
                Orders = ordersResp.Data?.ToList() ?? new List<VendorOrderSummaryDto>()
            };

            return Ok(ApiResponse<VendorDashboardDataDto>.SuccessResponse(dashboardData, "Dashboard data retrieved successfully"));
        }

        // GET: api/vendor/products
        [HttpGet("products")]
        public async Task<IActionResult> Products()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var profileResult = await _vendorProfileService.GetVendorProfileByUserIdAsync(userId);
            if (!profileResult.IsSuccess || profileResult.Data == null)
                return BadRequest(ApiResponse<object>.Fail("You are not registered as a vendor."));

            var profile = profileResult.Data;
            if (!profile.IsApproved && !profile.IsRejected)
                return Ok(ApiResponse<object>.SuccessResponse(new { status = "Pending/Rejected" }, "Vendor application status."));

            if (!profile.IsApproved)
                return BadRequest(ApiResponse<object>.Fail("Your vendor application was not approved. Please contact support."));

            var productsResp = await _productService.GetVendorProductsAsync(userId);
            var products = productsResp.IsSuccess && productsResp.Data != null
                ? productsResp.Data.ToList()
                : new List<VendorProductRowDto>();

            return Ok(ApiResponse<object>.SuccessResponse(products, "Vendor products retrieved successfully"));
        }

        // DELETE: api/vendor/product/{productId}
        [HttpDelete("product/{productId}")]
        public async Task<IActionResult> SoftDeleteProduct(string productId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _productService.SoftDeleteProductAsync(productId, userId);
            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Product removed from catalog."));
        }

        // POST: api/vendor/become
        [HttpPost("become")]
        public async Task<IActionResult> BecomeVendor([FromBody] BecomeVendorDto request)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new BecomeVendorCommand(userId, request));
            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Vendor profile created successfully."));
        }
    }
}

