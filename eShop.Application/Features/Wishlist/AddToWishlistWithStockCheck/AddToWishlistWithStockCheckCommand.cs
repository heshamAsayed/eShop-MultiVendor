using MediatR;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.WishLists;

namespace eShop.Application.Features.Wishlist.AddToWishlistWithStockCheck
{
    /// <summary>
    /// Command لإضافة منتج للـ Wishlist بشرط أن يكون Stock == 0
    /// لو الـ Stock > 0 يرجع error "المنتج متاح، أضفه للكارت"
    /// </summary>
    public class AddToWishlistWithStockCheckCommand : IRequest<ServiceResponse<GetWishlistDto>>
    {
        public string UserId { get; set; }
        public string ProductId { get; set; }

        public AddToWishlistWithStockCheckCommand(string userId, string productId)
        {
            UserId = userId;
            ProductId = productId;
        }
    }
}
