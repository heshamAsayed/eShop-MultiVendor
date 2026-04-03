using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Product.GetEditProduct
{
    public record GetEditProductQuery(string productId) : IRequest<ServiceResponse<GetProduct>>;
}
