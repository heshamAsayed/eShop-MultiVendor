using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Models.Category;

namespace SwiftCart.Views.Shared.Components.Header
{
    public class HeaderViewComponent(
        ICategoryService _categoryService,
        ICartService _cartService,
        IMapper _mapper
        ) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var Categories = await _categoryService.GetCategoriesAsync();

            if (Categories.Data == null)
                return Content("");

            var userId = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(userId))
            {
                var cartItems = await _cartService.GetCartItems(userId);
                if (cartItems.IsSuccess && cartItems.Data != null)
                {
                    ViewBag.CartCount = cartItems.Data.Sum(x => x.Quantity);
                }
            }

            return View(_mapper.Map<IList<GetCategories>>(Categories.Data));
        }
    }
}
