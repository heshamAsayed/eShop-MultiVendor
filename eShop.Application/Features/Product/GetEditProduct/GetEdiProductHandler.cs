using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces;

namespace eShop.Application.Features.Product.GetEditProduct
{
    public class GetEdiProductHandler(IProductService _productService) : IRequestHandler<GetEditProductQuery, ServiceResponse<GetProduct>>
    {
        public async Task<ServiceResponse<GetProduct>> Handle(GetEditProductQuery request, CancellationToken cancellationToken)
        {
            return await _productService.GetProductById(request.productId);
        }
    }
}
