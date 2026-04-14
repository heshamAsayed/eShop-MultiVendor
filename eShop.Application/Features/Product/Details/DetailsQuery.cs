using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Product.Details
{
    public record DetailsQuery(string id) : IRequest<ServiceResponse<GetProduct>>;
}
