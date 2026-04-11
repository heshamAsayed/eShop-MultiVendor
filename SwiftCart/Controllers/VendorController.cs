using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Vendor;
using SwiftCart.Application.Features.Vendor.BecomeVendor;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Application.Services.Interfaces.Orders;
using SwiftCart.Application.Services.Interfaces.Vendors;
using SwiftCart.Core.Statics;
using SwiftCart.Models.Identity;
using SwiftCart.Models.Vendor;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    public class VendorController : Controller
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

        // GET: /Vendor/Index
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var profileResult = await _vendorProfileService.GetVendorProfileByUserIdAsync(userId);
            if (!profileResult.IsSuccess || profileResult.Data == null)
            {
                TempData["Error"] = profileResult.Message ?? "You are not registered as a vendor.";
                return RedirectToAction("Index", "Profile");
            }

            var profile = profileResult.Data;
            if (!profile.IsApproved && !profile.IsRejected)
                return View("PendingApproval");

            if (!profile.IsApproved)
            {
                TempData["Error"] = "Your vendor application was not approved. Please contact support.";
                return RedirectToAction("Index", "Profile");
            }

            var productsResp = await _productService.GetVendorProductsAsync(userId);
            var ordersResp = await _orderService.GetVendorOrdersAsync(userId);

            var products = productsResp.IsSuccess && productsResp.Data != null
                ? productsResp.Data.ToList()
                : new List<VendorProductRowDto>();
            var orders = ordersResp.IsSuccess && ordersResp.Data != null
                ? ordersResp.Data.ToList()
                : new List<VendorOrderSummaryDto>();

            var dataDto = new VendorDashboardDataDto
            {
                Products = products,
                Orders = orders,
                ProductStats = BuildProductStats(products),
                OrderStats = BuildOrderStats(orders)
            };

            var model = _mapper.Map<VendorDashboardModel>(dataDto);
            model.StoreName = profile.StoreName;
            model.JoinedAt = profile.JoinedAt;

            return View(model);
        }

        // GET: /Vendor/Products
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Products()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var profileResult = await _vendorProfileService.GetVendorProfileByUserIdAsync(userId);
            if (!profileResult.IsSuccess || profileResult.Data == null)
            {
                TempData["Error"] = profileResult.Message ?? "You are not registered as a vendor.";
                return RedirectToAction("Index", "Profile");
            }

            var profile = profileResult.Data;
            if (!profile.IsApproved && !profile.IsRejected)
                return View("PendingApproval");

            if (!profile.IsApproved)
            {
                TempData["Error"] = "Your vendor application was not approved. Please contact support.";
                return RedirectToAction("Index", "Profile");
            }

            var productsResp = await _productService.GetVendorProductsAsync(userId);
            var products = productsResp.IsSuccess && productsResp.Data != null
                ? productsResp.Data.ToList()
                : new List<VendorProductRowDto>();

            var model = _mapper.Map<List<VendorProductRowModel>>(products);
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDeleteProduct(string productId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var result = await _productService.SoftDeleteProductAsync(productId, userId);
            if (!result.IsSuccess)
                TempData["Error"] = result.Message;
            else
                TempData["Success"] = result.Message ?? "Product removed from catalog.";

            return RedirectToAction(nameof(Index));
        }

        private static VendorProductStatsDto BuildProductStats(List<VendorProductRowDto> products)
        {
            var stats = new VendorProductStatsDto();
            if (products.Count == 0)
                return stats;

            stats.TotalSoldUnits = products.Sum(p => p.Sold);
            stats.TotalReturnsUnits = products.Sum(p => p.ReturnsCount);

            var maxSold = products.OrderByDescending(p => p.Sold).First();
            stats.MostSold = new VendorProductRankDto
            {
                ProductId = maxSold.Id,
                Name = maxSold.Name,
                Value = maxSold.Sold
            };
            var minSold = products.OrderBy(p => p.Sold).First();
            stats.LeastSold = new VendorProductRankDto
            {
                ProductId = minSold.Id,
                Name = minSold.Name,
                Value = minSold.Sold
            };

            var maxRet = products.OrderByDescending(p => p.ReturnsCount).First();
            stats.MostReturned = new VendorProductRankDto
            {
                ProductId = maxRet.Id,
                Name = maxRet.Name,
                Value = maxRet.ReturnsCount
            };
            var minRet = products.OrderBy(p => p.ReturnsCount).First();
            stats.LeastReturned = new VendorProductRankDto
            {
                ProductId = minRet.Id,
                Name = minRet.Name,
                Value = minRet.ReturnsCount
            };

            return stats;
        }

        private static VendorOrderStatsDto BuildOrderStats(List<VendorOrderSummaryDto> orders)
        {
            var stats = new VendorOrderStatsDto();
            var today = DateTime.UtcNow.Date;
            stats.OrdersTodayCount = orders.Count(o => o.OrderDate.Date == today);
            stats.CancelledOrdersCount = orders.Count(o =>
                string.Equals(o.Status, nameof(OrderStatus.Cancelled), StringComparison.OrdinalIgnoreCase));

            var activeStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                nameof(OrderStatus.Pending),
                nameof(OrderStatus.Processing),
                nameof(OrderStatus.Shipped)
            };

            var productOrderCounts = new Dictionary<string, (string Name, int OrderCount)>();
            foreach (var o in orders.Where(o => activeStatuses.Contains(o.Status)))
            {
                foreach (var line in o.VendorLines)
                {
                    if (!productOrderCounts.ContainsKey(line.ProductId))
                        productOrderCounts[line.ProductId] = (line.ProductName, 0);
                    var cur = productOrderCounts[line.ProductId];
                    productOrderCounts[line.ProductId] = (cur.Name, cur.OrderCount + 1);
                }
            }

            stats.ProductsWithActiveOrders = productOrderCounts
                .Select(kv => new VendorActiveOrderProductDto
                {
                    ProductId = kv.Key,
                    ProductName = kv.Value.Name,
                    ActiveOrderCount = kv.Value.OrderCount
                })
                .OrderByDescending(x => x.ActiveOrderCount)
                .ToList();

            return stats;
        }

        // POST: /api/vendor/become (JSON — unchanged URL for API clients)
        [HttpPost("/api/vendor/become")]
        [Authorize]
        [Consumes("application/json")]
        [Produces("application/json")]
        public async Task<IActionResult> BecomeVendor([FromBody] BecomeVendorModel request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { isSuccess = false, message = "Please login first." });

                var dto = _mapper.Map<BecomeVendorDto>(request);
                var result = await _mediator.Send(new BecomeVendorCommand(userId, dto));

                if (!result.IsSuccess)
                    return BadRequest(new { isSuccess = false, message = result.Message });

                return Ok(new
                {
                    isSuccess = true,
                    message = result.Message,
                    data = result.Data
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] BecomeVendor: {ex.Message}");
                return StatusCode(500, new { isSuccess = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}
