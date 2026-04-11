using MediatR;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Category.GetCategories
{
    public record GetCategoriesQuery : IRequest<ServiceResponse<IEnumerable<GetCategory>>>;
}
