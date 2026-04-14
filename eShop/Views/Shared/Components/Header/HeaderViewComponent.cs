using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using eShop.Application.Services.Interfaces;
using eShop.Application.Services.Interfaces.CartServices;
using eShop.Core.Entities.Identity;
using eShop.Models.Category;

namespace eShop.Views.Shared.Components.Header
{
    public class HeaderViewComponent(
        ICategoryService _categoryService,
        IMapper _mapper,
        ICartService _cartService,
        UserManager<ApplicationUser> _userManager
        ) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var Categories = await _categoryService.GetCategoriesAsync();

            if (Categories.Data == null)
                return Content("");

            var cartCount = 0;
            var userId = _userManager.GetUserId((System.Security.Claims.ClaimsPrincipal)User);

            if (!string.IsNullOrWhiteSpace(userId))
            {
                var cartCountResult = await _cartService.GetCartItemsCountAsync(userId);
                if (cartCountResult != null && cartCountResult.IsSuccess)
                {
                    cartCount = cartCountResult.Data;
                }
            }

            ViewBag.CartItemsCount = cartCount;
            return View(_mapper.Map<IList<GetCategories>>(Categories.Data));
        }
    }
}
