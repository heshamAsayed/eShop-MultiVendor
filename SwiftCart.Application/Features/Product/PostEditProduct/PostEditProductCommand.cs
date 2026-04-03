using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Product.PostEditProduct
{
    public record PostEditProductCommand(UpdateProduct Product) : IRequest<ServiceResponse<GetProduct>>;
}
