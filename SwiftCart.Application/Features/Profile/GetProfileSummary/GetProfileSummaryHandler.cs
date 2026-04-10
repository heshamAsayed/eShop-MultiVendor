using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Application.Services.Interfaces.Orders;

namespace SwiftCart.Application.Features.Profile.GetProfileSummary
{
    /// <summary>
    /// Handler ?????? ??? ???? ????? ??????
    /// </summary>
    public class GetProfileSummaryHandler : IRequestHandler<GetProfileSummaryQuery, ServiceResponse<object>>
    {
        private readonly IUserService _userService;
        private readonly ICartService _cartService;
        private readonly IWishlistService _wishlistService;

        public GetProfileSummaryHandler(
            IUserService userService,
            ICartService cartService,
            IWishlistService wishlistService)
        {
            _userService = userService;
            _cartService = cartService;
            _wishlistService = wishlistService;
        }

        public async Task<ServiceResponse<object>> Handle(GetProfileSummaryQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userResult = await _userService.GetUserByIdAsync(request.UserId);
                if (!userResult.IsSuccess || userResult.Data == null)
                    return new ServiceResponse<object>
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };

                var user = userResult.Data;
                var cartCountResponse = await _cartService.GetCartItemsCountAsync(user.Id.ToString());
                var wishlistItemsResponse = await _wishlistService.GetWishlistItems(user.Id.ToString());

                var cartCount = cartCountResponse.IsSuccess ? cartCountResponse.Data : 0;
                var wishlistCount = wishlistItemsResponse.IsSuccess ? wishlistItemsResponse.Data?.Count() ?? 0 : 0;

                var summary = new
                {
                    userId = user.Id,
                    fullName = user.FullName,
                    email = user.Email,
                    cartItemsCount = cartCount,
                    wishlistItemsCount = wishlistCount,
                    isVendor = user.VendorProfile != null
                };

                return new ServiceResponse<object>
                {
                    IsSuccess = true,
                    Data = summary
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Error getting profile summary: {ex.Message}"
                };
            }
        }
    }
}
