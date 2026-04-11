using MediatR;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Application.Services.Interfaces.Orders;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Features.Profile.GetProfileSummary
{
    /// <summary>
    /// Handler ?????? ??? ???? ????? ??????
    /// </summary>
    public class GetProfileSummaryHandler : IRequestHandler<GetProfileSummaryQuery, ServiceResponse<ProfileSummaryDto>>
    {
        private readonly IUserService _userService;
        private readonly ICartService _cartService;
        private readonly IWishlistService _wishlistService;
        private readonly IUnitOfWork _unitOfWork;

        public GetProfileSummaryHandler(
            IUserService userService,
            ICartService cartService,
            IWishlistService wishlistService,
            IUnitOfWork unitOfWork)
        {
            _userService = userService;
            _cartService = cartService;
            _wishlistService = wishlistService;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResponse<ProfileSummaryDto>> Handle(GetProfileSummaryQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userResult = await _userService.GetUserByIdAsync(request.UserId);
                if (!userResult.IsSuccess || userResult.Data == null)
                    return new ServiceResponse<ProfileSummaryDto>
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };

                var user = userResult.Data;
                var cartCountResponse = await _cartService.GetCartItemsCountAsync(user.Id.ToString());
                var wishlistItemsResponse = await _wishlistService.GetWishlistItems(user.Id.ToString());

                var cartCount = cartCountResponse.IsSuccess ? cartCountResponse.Data : 0;
                var wishlistCount = wishlistItemsResponse.IsSuccess ? wishlistItemsResponse.Data?.Count() ?? 0 : 0;

                var vendorProfile = await _unitOfWork.VendorProfiles.GetByIDAsync(request.UserId);
                var hasVp = vendorProfile != null;
                var approved = hasVp && vendorProfile!.IsApproved && !vendorProfile.IsRejected;
                var rejected = hasVp && vendorProfile!.IsRejected;

                var summary = new ProfileSummaryDto
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    CartItemsCount = cartCount,
                    WishlistItemsCount = wishlistCount,
                    HasVendorProfile = hasVp,
                    VendorIsApproved = hasVp && vendorProfile!.IsApproved,
                    VendorIsRejected = rejected,
                    IsVendor = approved
                };

                return new ServiceResponse<ProfileSummaryDto>
                {
                    IsSuccess = true,
                    Data = summary
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<ProfileSummaryDto>
                {
                    IsSuccess = false,
                    Message = $"Error getting profile summary: {ex.Message}"
                };
            }
        }
    }
}
