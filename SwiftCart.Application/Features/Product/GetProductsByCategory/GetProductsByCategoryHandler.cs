using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces;

namespace SwiftCart.Application.Features.Product.GetProductsByCategory
{
    public class GetProductsByCategoryHandler(IProductService _productService) : IRequestHandler<GetProductsByCategoryQuery, ServiceResponse<IEnumerable<GetProduct>>>
    {
        public async Task<ServiceResponse<IEnumerable<GetProduct>>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _productService.GetProductsByCategoryNameAsync(request.namecategory);
        }
    }
}
