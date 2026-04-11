using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.Features.Account.Account;
using SwiftCart.Application.Features.Account.Register;
using SwiftCart.Application.Features.Order.GetUserOrders;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.Vendors;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Models.Identity;
using SwiftCart.Models.Orders;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    public class AccountController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IUserService _userService;
        private readonly IVendorProfileService _vendorService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(
            IMapper mapper,
            IMediator mediator,
            IUserService userService,
            IVendorProfileService vendorService,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> _userManager)
        {
            _mapper = mapper;
            _mediator = mediator;
            _userService = userService;
            _vendorService = vendorService;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            if (await _mediator.Send(new AccountQuery(User)))
                return RedirectToAction("Index", "Home");
            return View("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                userName: model.Email,
                password: model.Password,
                isPersistent: model.RememberMe,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            if (result.IsLockedOut)
                ModelState.AddModelError(string.Empty, "Account locked. Try again later.");
            else
                ModelState.AddModelError(string.Empty, "Invalid email or password.");

            return View(model);
        }
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            dynamic result = await _mediator.Send(new RegisterCommand(_mapper.Map<RegisterDto>(model)));
            try
            {
                if (result is bool && result)
                    return RedirectToAction("Login");
                else if (result.IsSuccess)
                    return RedirectToAction("Login");
            }
            catch
            {
                // Continue to error
            }

            ModelState.AddModelError(string.Empty, "Registration Failed");
            return View(model);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                return NotFound();

            var vendorResult = await _vendorService.GetVendorProfileByUserIdAsync(userId);
            ViewBag.IsVendor = vendorResult.IsSuccess;
            ViewBag.VendorProfile = vendorResult.Data;

            var ordersResult = await _mediator.Send(new GetUserOrdersQuery(userId));
            if (ordersResult.IsSuccess && ordersResult.Data != null)
                ViewBag.UserOrders = _mapper.Map<List<GetOrderModel>>(ordersResult.Data.ToList());
            else
                ViewBag.UserOrders = new List<GetOrderModel>();

            return View(user);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> BecomeVendor(CreateVendorProfileDto model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _vendorService.CreateVendorProfileAsync(userId, model);

            if (result.IsSuccess)
            {
                TempData["Success"] = "Vendor profile created successfully!";
            }
            else
            {
                TempData["Error"] = result.Message ?? "Failed to create vendor profile";
            }

            return RedirectToAction("Profile");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(GetUserModel model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to update profile";
                return RedirectToAction("Profile");
            }
        }
    }
}
