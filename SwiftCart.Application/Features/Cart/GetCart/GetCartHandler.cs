using MediatR;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Cart.GetCart
{
    /// <summary>
    /// Handler ?????? ??? ?????
    /// </summary>
    public class GetCartHandler : IRequestHandler<GetCartQuery, ServiceResponse<GetCartDto>>
    {
        private readonly ICartService _cartService;
        private readonly IUserService _userService;

        public GetCartHandler(ICartService cartService, IUserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        public async Task<ServiceResponse<GetCartDto>> Handle(GetCartQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // ?????? ??? ?????? ????????
                var userResult = await _userService.GetUserByIdAsync(request.UserId);
                if (!userResult.IsSuccess || userResult.Data == null)
                    return new ServiceResponse<GetCartDto> 
                    { 
                        IsSuccess = false, 
                        Message = "User not found" 
                    };

                var user = userResult.Data;

                // ?????? ??? ????? ?????
                var cartResponse = await _cartService.GetCartItems(user.Id.ToString());
                if (!cartResponse.IsSuccess)
                    return new ServiceResponse<GetCartDto> 
                    { 
                        IsSuccess = false, 
                        Message = cartResponse.Message 
                    };

                // ???? DTO ??? Cart
                var cartDto = new GetCartDto
                {
                    Id = user.Cart?.Id ?? string.Empty,
                    UserId = user.Id,
                    Items = cartResponse.Data?.ToList() ?? new List<GetCartItemDto>(),
                    TotalPrice = cartResponse.Data?.Sum(item => item.TotalPrice) ?? 0
                };

                return new ServiceResponse<GetCartDto> 
                { 
                    IsSuccess = true, 
                    Data = cartDto 
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<GetCartDto> 
                { 
                    IsSuccess = false, 
                    Message = $"Error getting cart: {ex.Message}" 
                };
            }
        }
    }
}
