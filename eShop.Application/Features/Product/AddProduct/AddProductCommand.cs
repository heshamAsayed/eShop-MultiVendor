using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Product.AddProduct
{
    public record AddProductCommand(CreateProduct product) : IRequest<ServiceResponse<GetProduct>>;
}
