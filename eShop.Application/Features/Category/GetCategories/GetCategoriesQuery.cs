using MediatR;
using eShop.Application.DTOs.Category;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Category.GetCategories
{
    public record GetCategoriesQuery : IRequest<ServiceResponse<IEnumerable<GetCategory>>>;
}
