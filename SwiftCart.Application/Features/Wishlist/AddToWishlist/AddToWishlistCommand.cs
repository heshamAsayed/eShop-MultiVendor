using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;

namespace SwiftCart.Application.Features.Wishlist.AddToWishlist
{
    /// <summary>
    /// Command ?????? ???? ??? ???????
    /// </summary>
    public class AddToWishlistCommand : IRequest<ServiceResponse<GetWishlistDto>>
    {
        public string UserId { get; set; }
        public string ProductId { get; set; }

        public AddToWishlistCommand(string userId, string productId)
        {
            UserId = userId;
            ProductId = productId;
        }
    }
}
