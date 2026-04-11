using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;

namespace SwiftCart.Application.Services.Interfaces.CartServices
{
    public interface IWishlistService
    {
        Task<ServiceResponse<bool>> AddProduct(GetProduct product, GetUser user);
        Task<ServiceResponse<bool>> DeleteProduct(GetProduct product, GetUser user);
        Task<ServiceResponse<bool>> CheckProduct(GetProduct product, GetUser user);
        Task<ServiceResponse<IEnumerable<GetWishlistProductDto>>> GetWishlistItems(string userId);
        Task<ServiceResponse<GetWishlistDto>> AddItem(GetProduct product, string userId);
        Task<ServiceResponse<bool>> DeleteItem(GetProduct product, GetWishlistDto wishlist);

        // ✅ NEW: Stock-based wishlist — يقبل الإضافة فقط لو Stock == 0
        Task<ServiceResponse<GetWishlistDto>> AddToWishlistWithStockCheckAsync(string productId, string userId);
    }
}

