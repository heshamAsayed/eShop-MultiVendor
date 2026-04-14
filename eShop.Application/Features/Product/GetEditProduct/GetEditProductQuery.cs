using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Product.GetEditProduct
{
    public record GetEditProductQuery(string productId) : IRequest<ServiceResponse<GetProduct>>;
}
