using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Product;

namespace SwiftCart.Views.Shared.Components.SearchFilter
{
    public class SearchFilterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(ProductSearchResultDto model)
        {
            return View(model);
        }
    }
}
