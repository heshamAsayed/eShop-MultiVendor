using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.Features.Profile.GetOrdersStats;
using SwiftCart.Application.Features.Profile.GetProfileSummary;
using SwiftCart.Application.Features.Vendor.BecomeVendor;
using SwiftCart.Models.Identity;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public ProfileController(IMapper mapper, IMediator mediator)
        {
            this._mapper = mapper;
            this._mediator = mediator;
        }

        // ==============================
        // Helper: Get Current User ID
        // ==============================
        private string? GetCurrentUserId()
        {
            if (!User.Identity!.IsAuthenticated)
                return null;

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(userId) ? null : userId;
        }

        // ==============================
        // GET: /Profile/Index
        // ==============================
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var result = await _mediator.Send(new GetProfileSummaryQuery(userId));

            if (!result.IsSuccess)
            {
                ViewBag.IsVendor = false;
                ViewBag.HasVendorProfile = false;
                ViewBag.VendorIsApproved = false;
                ViewBag.VendorIsRejected = false;
                return View(new UpdateUserModel());
            }

            ViewBag.IsVendor = result.Data?.IsVendor ?? false;
            ViewBag.HasVendorProfile = result.Data?.HasVendorProfile ?? false;
            ViewBag.VendorIsApproved = result.Data?.VendorIsApproved ?? false;
            ViewBag.VendorIsRejected = result.Data?.VendorIsRejected ?? false;
            var model = _mapper.Map<UpdateUserModel>(result.Data);
            return View(model ?? new UpdateUserModel());
        }

        // POST: /Profile/BecomeVendor (form + antiforgery — MVC)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BecomeVendor(BecomeVendorModel model)
        {
            if (!model.AcceptTerms)
                ModelState.AddModelError(nameof(model.AcceptTerms), "You must read and accept the vendor terms.");

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please correct the form and accept the terms to continue.";
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var dto = _mapper.Map<BecomeVendorDto>(model);
            var result = await _mediator.Send(new BecomeVendorCommand(userId, dto));

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Message ?? "Could not create vendor profile.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Welcome! Your vendor profile was created.";
            return RedirectToAction("Index", "Vendor");
        }

        // ==============================
        // GET: /Profile/Summary
        // ==============================
        [HttpGet]
        public async Task<IActionResult> GetProfileSummary()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first" });

                var result = await _mediator.Send(new GetProfileSummaryQuery(userId));

                if (!result.IsSuccess)
                    return Json(new { isSuccess = false, message = result.Message });

                return Json(new { isSuccess = true, data = result.Data });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetProfileSummary: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: /Profile/OrdersStats
        // ==============================
        [HttpGet]
        public async Task<IActionResult> GetOrdersStats()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first" });

                var result = await _mediator.Send(new GetOrdersStatsQuery(userId));

                if (!result.IsSuccess)
                    return Json(new { isSuccess = false, message = result.Message });

                return Json(new { isSuccess = true, data = result.Data });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetOrdersStats: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ==============================
        // GET: /Profile/Dashboard
        // ==============================
        public async Task<IActionResult> Dashboard()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            // Get both summary and stats
            var summaryResult = await _mediator.Send(new GetProfileSummaryQuery(userId));
            var statsResult = await _mediator.Send(new GetOrdersStatsQuery(userId));

            ViewBag.IsVendor = summaryResult.IsSuccess && (summaryResult.Data?.IsVendor ?? false);

            var viewModel = new
            {
                Summary = summaryResult.IsSuccess ? summaryResult.Data : null,
                Stats = statsResult.IsSuccess ? statsResult.Data : null
            };

            return View(viewModel);
        }

        
    }
}
