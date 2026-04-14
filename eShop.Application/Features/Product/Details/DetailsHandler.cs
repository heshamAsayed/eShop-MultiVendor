using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces;

namespace eShop.Application.Features.Product.Details
{
    public class DetailsHandler(IProductService _productService) : IRequestHandler<DetailsQuery, ServiceResponse<GetProduct>>
    {
        public async Task<ServiceResponse<GetProduct>> Handle(DetailsQuery requst, CancellationToken cancellationToken)
        {
            return await _productService.GetProductById(requst.id);
        }
    }
}
