using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces;

namespace eShop.Application.Features.Product.AddProduct
{
    public class AddProductHandler(IProductService _productService) : IRequestHandler<AddProductCommand, ServiceResponse<GetProduct>>
    {
        public async Task<ServiceResponse<GetProduct>> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            return await _productService.CreateProduct(request.product);
        }
    }
}
