using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces;

namespace eShop.Application.Features.Product.GetProductsByCategory
{
    public class GetProductsByCategoryHandler(IProductService _productService) : IRequestHandler<GetProductsByCategoryQuery, ServiceResponse<IEnumerable<GetProduct>>>
    {
        public async Task<ServiceResponse<IEnumerable<GetProduct>>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _productService.GetProductsByCategoryNameAsync(request.namecategory);
        }
    }
}
