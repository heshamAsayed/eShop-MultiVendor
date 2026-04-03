using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Product.DeleteProduct
{
    public record DeleteProductCommand(string id) : IRequest<ServiceResponse<GetProduct>>;
}




