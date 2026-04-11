using SwiftCart.Application.DTOs.Product;

namespace SwiftCart.Application.Services.Interfaces
{
    public interface IProductSearchService
    {
        Task<ProductSearchResultDto> SearchProductsAsync(ProductSearchQuery query, CancellationToken cancellationToken = default);
    }
}
