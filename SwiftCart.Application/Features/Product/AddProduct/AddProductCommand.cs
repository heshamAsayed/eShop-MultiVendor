using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Product.AddProduct
{
    public record AddProductCommand(CreateProduct product) : IRequest<ServiceResponse<GetProduct>>;
}
