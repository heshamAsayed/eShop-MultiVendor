using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Product.DeleteProduct
{
    public record DeleteProductCommand(string id) : IRequest<ServiceResponse<GetProduct>>;
}




