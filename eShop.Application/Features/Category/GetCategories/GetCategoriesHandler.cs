using MediatR;
using eShop.Application.DTOs.Category;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces;

namespace eShop.Application.Features.Category.GetCategories
{
    public class GetCategoriesHandler(ICategoryService categoryService)
        : IRequestHandler<GetCategoriesQuery, ServiceResponse<IEnumerable<GetCategory>>>
    {
        public Task<ServiceResponse<IEnumerable<GetCategory>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            return categoryService.GetCategoriesAsync();
        }
    }
}
