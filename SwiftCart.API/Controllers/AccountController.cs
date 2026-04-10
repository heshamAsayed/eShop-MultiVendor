using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.Features.Account.Login;
using SwiftCart.Application.Features.Account.Register;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.Vendors;
using System.Security.Claims;

namespace SwiftCart.API.Controllers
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

        // ==============================
        // LOGIN
        // ==============================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid data" });

            var result = await _mediator.Send(
                new LoginCommand(_mapper.Map<LoginUserDto>(model)));

            if (!result.IsSuccess)
                return Unauthorized(new { message = "Invalid credentials" });

            return Ok(new
            {
                message = "Login successful",
                Data = result.Data
            });
        }

        // ==============================
        // REGISTER
        // ==============================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid data" });

            var result = await _mediator.Send(
                new RegisterCommand(_mapper.Map<RegisterDto>(model)));

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = "User registered successfully" });
        }

        // ==============================
        // GET PROFILE
        // ==============================
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userService.GetUserByIdAsync(userId);

            if (!user.IsSuccess)
                return NotFound(new { message = "User not found" });

            var vendorResult = await _vendorService.GetVendorProfileByUserIdAsync(userId);

            return Ok(new
            {
                user = user.Data,
                isVendor = vendorResult.IsSuccess,
                vendorProfile = vendorResult.Data
            });
        }

        // ==============================
        // BECOME VENDOR
        // ==============================
        [Authorize]
        [HttpPost("become-vendor")]
        public async Task<IActionResult> BecomeVendor([FromBody] CreateVendorProfileDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _vendorService.CreateVendorProfileAsync(userId, dto);

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = "Vendor profile created successfully" });
        }

        // ==============================
        // UPDATE PROFILE
        // ==============================
        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var result = await _userService.UpdateProfileAsync(dto);

                if (!result.IsSuccess)
                    return BadRequest(new { message = result.Message });

                return Ok(new { message = "Profile updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }
}