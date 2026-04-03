using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces;

namespace SwiftCart.Application.Features.Product.GetEditProduct
{
    public class GetEdiProductHandler(IProductService _productService) : IRequestHandler<GetEditProductQuery, ServiceResponse<GetProduct>>
    {
        public async Task<ServiceResponse<GetProduct>> Handle(GetEditProductQuery request, CancellationToken cancellationToken)
        {
            return await _productService.GetProductById(request.productId);
        }
    }
}
