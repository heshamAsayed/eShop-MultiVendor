using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces;

namespace SwiftCart.Application.Features.Product.AddProduct
{
    public class AddProductHandler(IProductService _productService) : IRequestHandler<AddProductCommand, ServiceResponse<GetProduct>>
    {
        public async Task<ServiceResponse<GetProduct>> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            return await _productService.CreateProduct(request.product);
        }
    }
}
