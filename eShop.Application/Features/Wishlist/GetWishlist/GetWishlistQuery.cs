using MediatR;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.WishLists;

namespace eShop.Application.Features.Wishlist.GetWishlist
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
