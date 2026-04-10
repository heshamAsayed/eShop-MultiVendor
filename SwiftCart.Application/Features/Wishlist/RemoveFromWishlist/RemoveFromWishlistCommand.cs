using MediatR;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Wishlist.RemoveFromWishlist
{
    /// <summary>
    /// Command ???? ???? ?? ???????
    /// </summary>
    public class RemoveFromWishlistCommand : IRequest<ServiceResponse<bool>>
    {
        public string UserId { get; set; }
        public string ProductId { get; set; }

        public RemoveFromWishlistCommand(string userId, string productId)
        {
            UserId = userId;
            ProductId = productId;
        }
    }
}
