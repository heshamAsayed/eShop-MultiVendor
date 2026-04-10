using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Models.Category;

namespace SwiftCart.Views.Shared.Components.Header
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

            int number = (await _cartService.GetCartItemsCountAsync(_userManager.GetUserId((System.Security.Claims.ClaimsPrincipal)User))).Data;
            ViewBag.CartItemsCount = number;
            return View(_mapper.Map<IList<GetCategories>>(Categories.Data));
        }
    }
}
