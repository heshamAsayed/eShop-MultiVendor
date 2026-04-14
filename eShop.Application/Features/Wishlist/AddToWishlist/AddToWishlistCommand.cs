using MediatR;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.WishLists;

namespace eShop.Application.Features.Wishlist.AddToWishlist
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
