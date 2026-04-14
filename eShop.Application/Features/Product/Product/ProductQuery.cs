using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Product.Product
{
    public record ProductQuery : IRequest<ServiceResponse<IEnumerable<GetProduct>>>;
}
