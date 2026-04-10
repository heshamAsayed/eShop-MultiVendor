using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Wishlist.GetWishlist
{
    /// <summary>
    /// Handler ?????? ??? ????? ???????
    /// </summary>
    public class GetWishlistHandler : IRequestHandler<GetWishlistQuery, ServiceResponse<IEnumerable<GetWishlistProductDto>>>
    {
        private readonly IWishlistService _wishlistService;

        public GetWishlistHandler(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        public async Task<ServiceResponse<IEnumerable<GetWishlistProductDto>>> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _wishlistService.GetWishlistItems(request.UserId);
                return result;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<IEnumerable<GetWishlistProductDto>>
                {
                    IsSuccess = false,
                    Message = $"Error getting wishlist: {ex.Message}"
                };
            }
        }
    }
}
