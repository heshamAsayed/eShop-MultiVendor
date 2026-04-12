using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.API.Models;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.Features.Profile.GetOrdersStats;
using SwiftCart.Application.Features.Profile.GetProfileSummary;
using SwiftCart.Application.Features.Vendor.BecomeVendor;
using System.Security.Claims;

namespace SwiftCart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public ProfileController(IMapper mapper, IMediator mediator)
        {
            _mapper = mapper;
            _mediator = mediator;
        }

        private string? GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // GET: api/profile
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetProfileSummaryQuery(userId));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Failed to retrieve profile"));

            var model = _mapper.Map<UpdateUserDto>(result.Data);
            return Ok(ApiResponse<UpdateUserDto>.SuccessResponse(model, "Profile retrieved successfully"));
        }

        // POST: api/profile/become-vendor
        [HttpPost("become-vendor")]
        public async Task<IActionResult> BecomeVendor([FromBody] BecomeVendorDto model)
        {
            if (!model.AcceptTerms)
                return BadRequest(ApiResponse<object>.Fail("You must accept the vendor terms."));

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new BecomeVendorCommand(userId, model));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Could not create vendor profile."));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Vendor profile created successfully."));
        }

        // GET: api/profile/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetProfileSummary()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetProfileSummaryQuery(userId));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Profile summary retrieved"));
        }

        // GET: api/profile/orders-stats
        [HttpGet("orders-stats")]
        public async Task<IActionResult> GetOrdersStats()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new GetOrdersStatsQuery(userId));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Orders statistics retrieved"));
        }

        // GET: api/profile/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var summaryResult = await _mediator.Send(new GetProfileSummaryQuery(userId));
            var statsResult = await _mediator.Send(new GetOrdersStatsQuery(userId));

            var dashboardData = new
            {
                Summary = summaryResult.IsSuccess ? summaryResult.Data : null,
                Stats = statsResult.IsSuccess ? statsResult.Data : null
            };

            return Ok(ApiResponse<object>.SuccessResponse(dashboardData, "Dashboard data retrieved"));
        }
    }
}



