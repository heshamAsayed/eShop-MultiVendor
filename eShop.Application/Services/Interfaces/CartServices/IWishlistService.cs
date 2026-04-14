using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.WishLists;

namespace eShop.Application.Services.Interfaces.CartServices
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

