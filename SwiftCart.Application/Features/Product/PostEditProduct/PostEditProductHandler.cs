using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces;

namespace SwiftCart.Application.Features.Product.PostEditProduct
{
    public class PostEditProductHandler(IProductService _productService) : IRequestHandler<PostEditProductCommand, ServiceResponse<GetProduct>>
    {
        public async Task<ServiceResponse<GetProduct>> Handle(PostEditProductCommand request, CancellationToken cancellationToken)
        {
            return await _productService.UpdateProduct(request.Product);
        }
    }
}
