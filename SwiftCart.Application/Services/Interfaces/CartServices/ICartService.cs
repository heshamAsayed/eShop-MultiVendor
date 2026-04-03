using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Services.Interfaces.CartServices
{
    public interface ICartService
    {
        Task<ServiceResponse<GetCartDto>> AddItem(GetProduct product, GetUser user);
        Task<ServiceResponse<bool>> DeleteItem(GetProduct product, GetCartDto cart);
        Task<ServiceResponse<GetCartItemDto>> IncreaseQunatity(int number, GetCartItemDto cartItemDto);
        Task<ServiceResponse<GetCartItemDto>> DecreaseQunatity(int number, GetCartItemDto cartItemDto);
        Task<ServiceResponse<IEnumerable<GetCartItemDto>>> GetCartItems(string userId);
        Task<ServiceResponse<bool>> AddProduct(string userId, string productId, int quantity);
        Task<ServiceResponse<bool>> UpdateItemQuantity(string itemId, int quantity);
        Task<ServiceResponse<bool>> RemoveItem(string itemId);
    }
}
