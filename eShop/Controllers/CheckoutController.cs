using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using eShop.Application.DTOs.Orders;
using eShop.Application.Features.Cart.ClearCart;
using eShop.Application.Features.Order.CreateOrder;
using eShop.Application.Features.Order.GetOrderById;
using eShop.Application.Services.Interfaces.Auth;
using eShop.Application.Services.Interfaces.CartServices;
using eShop.Core.Entities.Identity;
using eShop.Models.Identity;
using System.Security.Claims;

namespace eShop.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IMediator _mediator;
        private readonly ICartService _cartService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public CheckoutController(IMediator mediator, ICartService cartService, IUserService userService, UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _mediator = mediator;
            _cartService = cartService;
            _userService = userService;
            _userManager = userManager;
            _mapper = mapper;
        }
        [HttpGet]
        //public async Task<IActionResult> GetData()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    if (string.IsNullOrEmpty(userId))
        //        return Unauthorized();
        //    var cartItems = await _cartService.GetCartItems(userId);
        //    var cartTotal = cartItems?.Data.Sum(i => i.TotalPrice) ?? 0;
        //    return Ok(new { CartItems = cartItems?.Data, CartTotal = cartTotal });
        //}

        //[HttpGet("V2")]
        //public Task<IActionResult> Index() => View();

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var cartItems = await _cartService.GetCartItems(userId);

            ViewBag.CartItemsJson = Newtonsoft.Json.JsonConvert.SerializeObject(
                 cartItems?.Data.Select(i => new
                 {
                     name = i.ProductName,
                     price = i.ProductPrice.ToString("F2"),
                     quantity = i.Quantity.ToString()
                 })
             );
            ViewBag.UserData = _mapper.Map<GetUserModel>((await _userService.GetUserByIdAsync(userId)).Data);
            ViewBag.CartItems = cartItems.Data;
            ViewBag.CartTotal = cartItems.Data.Sum(i => i.TotalPrice);

            var model = new CreateOrderDto
            {
                UserId = userId,
                Items = cartItems.Data.Select(i => new CreateOrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.ProductPrice
                }).ToList()
            };
            ViewBag.OrderItemsJson = Newtonsoft.Json.JsonConvert.SerializeObject(model.Items);
            return View(model);
        }







        [HttpPost]
        public async Task<IActionResult> ProcessCheckout([FromBody] CreateOrderDto orderDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            if (orderDto == null)
                return Ok(new { isSuccess = false, message = "Invalid order request" });

            var cartItems = await _cartService.GetCartItems(userId);
            if (cartItems?.Data == null || !cartItems.Data.Any())
                return Ok(new { isSuccess = false, message = "Cart is empty" });

            orderDto.UserId = userId;
            orderDto.Items = cartItems!.Data.Select(i => new CreateOrderItemDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.ProductPrice
            }).ToList();

            var result = await _mediator.Send(new CreateOrderCommand(userId, orderDto));

            if (!result.IsSuccess)
                return Ok(new { isSuccess = false, message = result.Message ?? "Failed to create order" });

            if (!string.Equals(orderDto.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                await _mediator.Send(new ClearCartCommand(userId));
            }

            return Ok(new { isSuccess = true, orderId = result.Data.Id });

        }



        //[HttpPost]
        //public async Task<IActionResult> ProcessCheckout(CreateOrderDto orderDto)
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    if (string.IsNullOrEmpty(userId))
        //        return Unauthorized();

        //    orderDto.UserId = userId;

        //    var cartItems = await _cartService.GetCartItems(userId);
        //    orderDto.Items = cartItems.Data.Select(i => new CreateOrderItemDto
        //    {
        //        ProductId = i.ProductId,
        //        Quantity = i.Quantity,
        //        Price = i.ProductPrice
        //    }).ToList();

        //    var result = await _mediator.Send(new CreateOrderCommand(userId, orderDto));

        //    if (!result.IsSuccess)
        //    {
        //        TempData["Error"] = result.Message ?? "Failed to create order";
        //        return RedirectToAction("Index");
        //    }

        //    TempData["Success"] = "Order placed successfully!";
        //    return RedirectToAction("OrderConfirmation", new { orderId = result.Data.Id });
        //}

        [HttpGet]
	public async Task<IActionResult> OrderConfirmation(string orderId)
	{
	    var result = await _mediator.Send(new GetOrderByIdQuery(orderId));
	
	    if (!result.IsSuccess)
	        return NotFound();
	
	    return View(result.Data);
	}
    }
}
