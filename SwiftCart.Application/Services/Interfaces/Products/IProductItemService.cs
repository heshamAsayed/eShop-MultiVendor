using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces.Products
{
    public interface IProductItemService
    {
        Task<ServiceResponse<GetProductItemDto>> CreateProductItemAsync(CreateProductItemDto itemDto);
        Task<ServiceResponse<GetProductItemDto>> GetProductItemByIdAsync(string id);
        Task<ServiceResponse<IEnumerable<GetProductItemDto>>> GetProductItemsByProductIdAsync(string productId);
        Task<ServiceResponse<IEnumerable<GetProductItemDto>>> GetAllProductItemsAsync();
        Task<ServiceResponse<GetProductItemDto>> UpdateProductItemAsync(string itemId, UpdateProductItemDto itemDto);
        Task<ServiceResponse<bool>> DeleteProductItemAsync(string itemId);
    }
}
