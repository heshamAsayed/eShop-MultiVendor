using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Wishlist.AddToWishlist
{
    /// <summary>
    /// Handler ?????? ???? ??? ???????
    /// </summary>
    public class AddToWishlistHandler : IRequestHandler<AddToWishlistCommand, ServiceResponse<GetWishlistDto>>
    {
        private readonly IWishlistService _wishlistService;

        public AddToWishlistHandler(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        public async Task<ServiceResponse<GetWishlistDto>> Handle(AddToWishlistCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(request.ProductId))
                    return new ServiceResponse<GetWishlistDto>
                    {
                        IsSuccess = false,
                        Message = "Product ID is required"
                    };

                var productDto = new GetProduct { Id = request.ProductId };
                var result = await _wishlistService.AddItem(productDto, request.UserId);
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
