using MediatR;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.WishLists;
using eShop.Application.Services.Interfaces.CartServices;

namespace eShop.Application.Features.Wishlist.GetWishlist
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
