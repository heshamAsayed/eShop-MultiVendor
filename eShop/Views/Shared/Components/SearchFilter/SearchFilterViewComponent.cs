using Microsoft.AspNetCore.Mvc;
using eShop.Application.DTOs.Product;

namespace eShop.Views.Shared.Components.SearchFilter
{
    public class SearchFilterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(ProductSearchResultDto model)
        {
            return View(model);
        }
    }
}
