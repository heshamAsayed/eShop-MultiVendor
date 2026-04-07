using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Services.Interfaces.Orders;
using SwiftCart.Application.DTOs.Orders;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(
            IOrderService orderService,
            IMapper mapper,
            ILogger<CheckoutController> logger)
        {
            _orderService = orderService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessCheckout(CreateOrderDto orderDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            orderDto.UserId = userId;

            var result = await _orderService.CreateOrderAsync(userId, orderDto);

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Message ?? "Failed to create order";
                return RedirectToAction("Index");
            }

            TempData["Success"] = "Order placed successfully!";
            return RedirectToAction("OrderConfirmation", new { orderId = result.Data.Id });
        }

        [HttpGet]
        public async Task<IActionResult> OrderConfirmation(string orderId)
        {
            var result = await _orderService.GetOrderByIdAsync(orderId);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }
    }
}
