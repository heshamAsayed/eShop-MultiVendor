using MediatR;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Cart.AddToCart
{
    /// <summary>
    /// Handler ?????? ???? ??? ?????
    /// </summary>
    public class AddToCartHandler : IRequestHandler<AddToCartCommand, ServiceResponse<GetCartDto>>
    {
        private readonly ICartService _cartService;
        private readonly IUserService _userService;

        public AddToCartHandler(ICartService cartService, IUserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        public async Task<ServiceResponse<GetCartDto>> Handle(AddToCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // ?????? ?? ?????? ?????
                if (string.IsNullOrEmpty(request.ProductId))
                    return new ServiceResponse<GetCartDto> 
                    { 
                        IsSuccess = false, 
                        Message = "Product ID is required" 
                    };

                // ?????? ??? ?????? ????????
                var userResult = await _userService.GetUserByIdAsync(request.UserId);
                if (!userResult.IsSuccess || userResult.Data == null)
                    return new ServiceResponse<GetCartDto> 
                    { 
                        IsSuccess = false, 
                        Message = "User not found" 
                    };

                var user = userResult.Data;
                var productDto = new GetProduct { Id = request.ProductId };

                // ????? ?????? ??? ?????
                var result = await _cartService.AddItem(productDto, user);
                return result;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<GetCartDto> 
                { 
                    IsSuccess = false, 
                    Message = $"Error adding product to cart: {ex.Message}" 
                };
            }
        }
    }
}
