using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Product.Details
{
    public record DetailsQuery(string id) : IRequest<ServiceResponse<GetProduct>>;
}
