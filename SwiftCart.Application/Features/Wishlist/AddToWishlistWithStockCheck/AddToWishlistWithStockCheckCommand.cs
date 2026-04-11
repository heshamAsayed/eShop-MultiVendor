using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;

namespace SwiftCart.Application.Features.Wishlist.AddToWishlistWithStockCheck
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
