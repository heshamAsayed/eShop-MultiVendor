using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;

namespace SwiftCart.Application.Features.Wishlist.GetWishlist
{
    /// <summary>
    /// Query ?????? ??? ????? ???????
    /// </summary>
    public class GetWishlistQuery : IRequest<ServiceResponse<IEnumerable<GetWishlistProductDto>>>
    {
        public string UserId { get; set; }

        public GetWishlistQuery(string userId)
        {
            UserId = userId;
        }
    }
}
