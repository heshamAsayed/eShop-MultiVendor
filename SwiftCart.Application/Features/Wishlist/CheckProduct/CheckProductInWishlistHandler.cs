using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Wishlist.CheckProduct
{
    /// <summary>
    /// Handler ?????? ?? ???? ???? ?? ???????
    /// </summary>
    public class CheckProductInWishlistHandler : IRequestHandler<CheckProductInWishlistQuery, ServiceResponse<bool>>
    {
        private readonly IWishlistService _wishlistService;

        public CheckProductInWishlistHandler(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        public async Task<ServiceResponse<bool>> Handle(CheckProductInWishlistQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var wishlistItems = await _wishlistService.GetWishlistItems(request.UserId);
                if (!wishlistItems.IsSuccess)
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        Message = wishlistItems.Message
                    };

                var exists = wishlistItems.Data?.Any(x => x.Id == request.ProductId) ?? false;
                return new ServiceResponse<bool>
                {
                    IsSuccess = true,
                    Data = exists
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<bool>
                {
                    IsSuccess = false,
                    Message = $"Error checking product in wishlist: {ex.Message}"
                };
            }
        }
    }
}
