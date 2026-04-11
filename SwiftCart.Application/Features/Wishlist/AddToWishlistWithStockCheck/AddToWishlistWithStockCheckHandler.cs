using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Wishlist.AddToWishlistWithStockCheck
{
    /// <summary>
    /// Handler يتحقق من الـ Stock قبل الإضافة للـ Wishlist
    /// لو الـ Stock > 0 يرجع رسالة واضحة توجيه المستخدم للكارت
    /// </summary>
    public class AddToWishlistWithStockCheckHandler
        : IRequestHandler<AddToWishlistWithStockCheckCommand, ServiceResponse<GetWishlistDto>>
    {
        private readonly IWishlistService _wishlistService;

        public AddToWishlistWithStockCheckHandler(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        public async Task<ServiceResponse<GetWishlistDto>> Handle(
            AddToWishlistWithStockCheckCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(request.ProductId))
                    return new ServiceResponse<GetWishlistDto>
                    {
                        IsSuccess = false,
                        Message = "Product ID is required"
                    };

                if (string.IsNullOrEmpty(request.UserId))
                    return new ServiceResponse<GetWishlistDto>
                    {
                        IsSuccess = false,
                        Message = "User ID is required"
                    };

                // ✅ استدعاء الـ method الجديدة التي تتحقق من الـ Stock
                var result = await _wishlistService.AddToWishlistWithStockCheckAsync(
                    request.ProductId,
                    request.UserId);

                return result;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<GetWishlistDto>
                {
                    IsSuccess = false,
                    Message = $"Error adding to wishlist: {ex.Message}"
                };
            }
        }
    }
}
