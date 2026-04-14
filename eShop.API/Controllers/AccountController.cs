using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Identity.Users;
using eShop.Application.DTOs.Identity.Vendor;
using eShop.Application.DTOs.Orders;
using eShop.Application.Features.Account.Login;
using eShop.Application.Features.Account.Register;
using eShop.Application.Features.Order.GetUserOrders;
using eShop.Application.Services.Interfaces.Auth;
using eShop.Application.Services.Interfaces.Vendors;
using System.Security.Claims;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IUserService _userService;
        private readonly IVendorProfileService _vendorService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            IMapper mapper,
            IMediator mediator,
            IUserService userService,
            IVendorProfileService vendorService,
            ILogger<AccountController> logger)
        {
            _mapper = mapper;
            _mediator = mediator;
            _userService = userService;
            _vendorService = vendorService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (User?.Identity?.IsAuthenticated == true)
                return Ok(ApiResponse<object>.SuccessResponse(null, "Authenticated"));

            return Unauthorized(ApiResponse<object>.Fail("Unauthenticated"));
        }

        // POST: api/account/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Invalid data"));

            var result = await _mediator.Send(new LoginCommand(model));

            if (!result.IsSuccess)
                return Unauthorized(ApiResponse<object>.Fail(result.Message ?? "Invalid credentials"));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, "Login successful"));
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            return Ok(ApiResponse<object>.SuccessResponse(null, "Login endpoint"));
        }

        // POST: api/account/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Invalid data"));

            var result = await _mediator.Send(new RegisterCommand(model));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(null, "User registered successfully"));
        }

        [HttpGet("register")]
        public IActionResult Register()
        {
            return Ok(ApiResponse<object>.SuccessResponse(null, "Register endpoint"));
        }

        // GET: api/account/profile
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> Profile()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse<object>.Fail("Unauthorized access"));

                var userResult = await _userService.GetUserByIdAsync(userId);
                if (!userResult.IsSuccess)
                    return NotFound(ApiResponse<object>.Fail("User not found"));

                var vendorResult = await _vendorService.GetVendorProfileByUserIdAsync(userId);

                var ordersResult = await _mediator.Send(new GetUserOrdersQuery(userId));
                var mappedOrders = ordersResult.IsSuccess
                    ? _mapper.Map<List<GetOrderDto>>(ordersResult.Data)
                    : new List<GetOrderDto>();

                var profileResponse = new
                {
                    User = userResult.Data,
                    IsVendor = vendorResult.IsSuccess,
                    VendorProfile = vendorResult.Data,
                    Orders = mappedOrders
                };

                return Ok(ApiResponse<object>.SuccessResponse(profileResponse, "Profile data retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching profile");
                return StatusCode(500, ApiResponse<object>.Fail("Internal server error"));
            }
        }

        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            // JWT tokens are stateless; client should discard token.
            return Ok(ApiResponse<object>.SuccessResponse(null, "Logged out successfully"));
        }

        // POST: api/account/become-vendor
        [Authorize]
        [HttpPost("become-vendor")]
        public async Task<IActionResult> BecomeVendor([FromBody] CreateVendorProfileDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized"));

            var result = await _vendorService.CreateVendorProfileAsync(userId, dto);

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Vendor profile created successfully"));
        }

        // PUT: api/account/profile
        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized"));

            try
            {
                var result = await _userService.UpdateProfileAsync(dto);

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail(result.Message));

                return Ok(ApiResponse<object>.SuccessResponse(null, "Profile updated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");
                return StatusCode(500, ApiResponse<object>.Fail("Internal server error"));
            }
        }
    }
}
