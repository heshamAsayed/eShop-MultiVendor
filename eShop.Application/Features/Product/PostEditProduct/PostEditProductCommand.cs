using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Product.PostEditProduct
{
    public record PostEditProductCommand(UpdateProduct Product) : IRequest<ServiceResponse<GetProduct>>;
}
