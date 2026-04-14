using eShop.Application.DTOs.Product;

namespace eShop.Application.Services.Interfaces
{
    public interface IProductSearchService
    {
        Task<ProductSearchResultDto> SearchProductsAsync(ProductSearchQuery query, CancellationToken cancellationToken = default);
    }
}
