using MediatR;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Cart.RemoveFromCart
{
    public class RemoveFromCartHandler : IRequestHandler<RemoveFromCartCommand, ServiceResponse<bool>>
    {
        private readonly ICartService _cartService;
        private readonly IUserService _userService;

        public RemoveFromCartHandler(ICartService cartService, IUserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        public async Task<ServiceResponse<bool>> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(request.ProductId))
                    return new ServiceResponse<bool> 
                    { 
                        IsSuccess = false, 
                        Message = "Product ID is required" 
                    };

                var userResult = await _userService.GetUserByIdAsync(request.UserId);
                if (!userResult.IsSuccess || userResult.Data == null)
                    return new ServiceResponse<bool> 
                    { 
                        IsSuccess = false, 
                        Message = "User not found" 
                    };

                var user = userResult.Data;

                var cartResponse = await _cartService.GetCartItems(user.Id.ToString());
                if (!cartResponse.IsSuccess)
                    return new ServiceResponse<bool> 
                    { 
                        IsSuccess = false, 
                        Message = cartResponse.Message 
                    };

                var cartDto = new GetCartDto
                {
                    Id = user.Cart?.Id ?? string.Empty,
                    UserId = user.Id,
                    Items = cartResponse.Data?.ToList() ?? new List<GetCartItemDto>(),
                    TotalPrice = cartResponse.Data?.Sum(item => item.TotalPrice) ?? 0
                };

                var productDto = new GetProduct { Id = request.ProductId };

                var result = await _cartService.DeleteItem(productDto, cartDto);
                return result;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<bool> 
                { 
                    IsSuccess = false, 
                    Message = $"Error removing product from cart: {ex.Message}" 
                };
            }
        }
    }
}
