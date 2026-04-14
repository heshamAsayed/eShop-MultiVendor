using eShop.Application.DTOs.Carts;
using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Services.Interfaces.CartServices
{
    public interface ICartService
    {
        Task<ServiceResponse<GetCartDto>> AddItem(GetProduct product, GetUser user);
        Task<ServiceResponse<bool>> DeleteItem(GetProduct product, GetCartDto cart);
        Task<ServiceResponse<GetCartItemDto>> IncreaseQunatity(int number, GetCartItemDto cartItemDto);
        Task<ServiceResponse<GetCartItemDto>> DecreaseQunatity(int number, GetCartItemDto cartItemDto);
        Task<ServiceResponse<IEnumerable<GetCartItemDto>>> GetCartItems(string userId);
        Task<ServiceResponse<int>> GetCartItemsCountAsync(string userId);
    }
}

