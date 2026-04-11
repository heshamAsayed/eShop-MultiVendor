using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.Features.Order.CreateOrder;
using SwiftCart.Application.Features.Order.GetOrderById;
using SwiftCart.Application.Features.Order.GetUserOrders;
using SwiftCart.Models.Orders;
using System.Security.Claims;
using AutoMapper;

namespace SwiftCart.Controllers
{
    public class OrderController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public OrderController(IMapper mapper, IMediator mediator)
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
        // GET: /Order/Index
        // ==============================
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var result = await _mediator.Send(new GetUserOrdersQuery(userId));

            if (!result.IsSuccess)
                return View(new List<GetOrderModel>());

            var model = _mapper.Map<List<GetOrderModel>>(result.Data);
            return View(model ?? new List<GetOrderModel>());
        }

        // ==============================
        // GET: /Order/GetOrderDetails/{orderId}
        // ==============================
        [HttpGet]
        public Task<IActionResult> GetOrderDetails(string orderId) => Details(orderId);

        // ==============================
        // GET: /Order/Details/{orderId}
        // ==============================
        public async Task<IActionResult> Details(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                return RedirectToAction("Index");

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

            if (!result.IsSuccess || result.Data == null)
                return NotFound();

            // Verify ownership
            if (result.Data.UserId != userId)
                return Forbid();

            var model = _mapper.Map<GetOrderModel>(result.Data);
            return View(model);
        }

        // ==============================
        // GET: /Order/Create
        // ==============================
        [HttpGet]
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            return View(new CreateOrderModel());
        }

        // ==============================
        // POST: /Order/Create
        // ==============================
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return RedirectToAction("Login", "Account");

                var dto = _mapper.Map<CreateOrderDto>(model);
                var result = await _mediator.Send(new CreateOrderCommand(userId, dto));

                if (!result.IsSuccess)
                {
                    ModelState.AddModelError("", result.Message);
                    return View(model);
                }

                TempData["Message"] = "Order created successfully!";
                return RedirectToAction("Details", new { orderId = result.Data?.Id });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Create: {ex.Message}");
                ModelState.AddModelError("", $"Server error: {ex.Message}");
                return View(model);
            }
        }

        // ==============================
        // GET: /Order/Status/{orderId}
        // ==============================
        [HttpGet]
        public async Task<IActionResult> GetOrderStatus(string orderId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(orderId))
                    return Json(new { isSuccess = false, message = "Order ID is required" });

                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Json(new { isSuccess = false, message = "Please login first" });

                var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

                if (!result.IsSuccess || result.Data == null)
                    return Json(new { isSuccess = false, message = "Order not found" });

                // Verify ownership
                if (result.Data.UserId != userId)
                    return Json(new { isSuccess = false, message = "Unauthorized" });

                return Json(new
                {
                    isSuccess = true,
                    orderId = result.Data.Id,
                    status = result.Data.Status,
                    isPaid = result.Data.IsPaid,
                    totalAmount = result.Data.TotalAmount,
                    createdAt = result.Data.CreatedAt
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetOrderStatus: {ex.Message}");
                return Json(new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}
