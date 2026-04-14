using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces;

namespace eShop.Application.Features.Product.Product
{
    public class ProductHandler(IProductService _productService) : IRequestHandler<ProductQuery, ServiceResponse<IEnumerable<GetProduct>>>
    {
        public async Task<ServiceResponse<IEnumerable<GetProduct>>> Handle(ProductQuery request, CancellationToken cancellationToken)
        {
            return await _productService.GetProductsAsync();
        }
    }
}
