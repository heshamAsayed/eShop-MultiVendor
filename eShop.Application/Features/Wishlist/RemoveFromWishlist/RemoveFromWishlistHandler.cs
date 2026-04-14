using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.WishLists;
using eShop.Application.Services.Interfaces.CartServices;

namespace eShop.Application.Features.Wishlist.RemoveFromWishlist
{
    /// <summary>
    /// Handler ???? ???? ?? ???????
    /// </summary>
    public class RemoveFromWishlistHandler : IRequestHandler<RemoveFromWishlistCommand, ServiceResponse<bool>>
    {
        private readonly IWishlistService _wishlistService;

        public RemoveFromWishlistHandler(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        public async Task<ServiceResponse<bool>> Handle(RemoveFromWishlistCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(request.ProductId))
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        Message = "Product ID is required"
                    };

                var wishlistItems = await _wishlistService.GetWishlistItems(request.UserId);
                if (!wishlistItems.IsSuccess)
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        Message = wishlistItems.Message
                    };

                var wishlistDto = new GetWishlistDto
                {
                    Id = string.Empty,
                    UserId = request.UserId,
                    Products = wishlistItems.Data?.ToList() ?? new List<GetWishlistProductDto>()
                };

                var productDto = new GetProduct { Id = request.ProductId };
                var result = await _wishlistService.DeleteItem(productDto, wishlistDto);
                return result;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<bool>
                {
                    IsSuccess = false,
                    Message = $"Error removing from wishlist: {ex.Message}"
                };
            }
        }
    }
}
