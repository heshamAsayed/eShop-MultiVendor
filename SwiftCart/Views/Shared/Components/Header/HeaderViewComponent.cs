using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Models.Category;

namespace SwiftCart.Views.Shared.Components.Header
{
    public class HeaderViewComponent(
        ICategoryService _categoryService,
        IMapper _mapper
        ) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var Categories = await _categoryService.GetCategoriesAsync();

            if (Categories.Data == null)
                return Content("");


            return View(_mapper.Map<IList<GetCategories>>(Categories.Data));
        }
    }
}
