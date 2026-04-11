using MediatR;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces;

namespace SwiftCart.Application.Features.Category.GetCategories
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
