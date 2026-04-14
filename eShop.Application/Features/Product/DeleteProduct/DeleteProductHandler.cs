using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces;

namespace eShop.Application.Features.Product.DeleteProduct
{
    public class DeleteProductHandler(IProductService _productService) : IRequestHandler<DeleteProductCommand, ServiceResponse<GetProduct>>
    {
        public async Task<ServiceResponse<GetProduct>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            return await _productService.DeleteProduct(request.id);
        }
    }
}




