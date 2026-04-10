using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Features.Profile.GetOrdersStats;
using SwiftCart.Application.Features.Profile.GetProfileSummary;
using SwiftCart.Models.Identity;
using System.Security.Claims;
using AutoMapper;

namespace SwiftCart.Controllers
{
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
                return View(new UpdateUserModel());

            var model = _mapper.Map<UpdateUserModel>(result.Data);
            return View(model ?? new UpdateUserModel());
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

            var viewModel = new
            {
                Summary = summaryResult.IsSuccess ? summaryResult.Data : null,
                Stats = statsResult.IsSuccess ? statsResult.Data : null
            };

            return View(viewModel);
        }

        
    }
}
