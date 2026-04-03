using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Product.Product
{
    public record ProductQuery : IRequest<ServiceResponse<IEnumerable<GetProduct>>>;
}
