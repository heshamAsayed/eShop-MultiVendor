using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces;

namespace SwiftCart.Application.Features.Product.Details
{
    public class DetailsHandler(IProductService _productService) : IRequestHandler<DetailsQuery, ServiceResponse<GetProduct>>
    {
        public async Task<ServiceResponse<GetProduct>> Handle(DetailsQuery requst, CancellationToken cancellationToken)
        {
            return await _productService.GetProductById(requst.id);
        }
    }
}
