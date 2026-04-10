using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Cart.GetCartCount
{
    /// <summary>
    /// Handler ????? ??? ??????? ?? ?????
    /// </summary>
    public class GetCartCountHandler : IRequestHandler<GetCartCountQuery, ServiceResponse<int>>
    {
        private readonly ICartService _cartService;
        private readonly IUserService _userService;

        public GetCartCountHandler(ICartService cartService, IUserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        public async Task<ServiceResponse<int>> Handle(GetCartCountQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // ?????? ?? ???? ????????
                var userResult = await _userService.GetUserByIdAsync(request.UserId);
                if (!userResult.IsSuccess)
                    return new ServiceResponse<int> 
                    { 
                        IsSuccess = false, 
                        Message = "User not found" 
                    };

                // ?????? ??? ??? ???????
                var countResponse = await _cartService.GetCartItemsCountAsync(request.UserId);
                return countResponse;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int> 
                { 
                    IsSuccess = false, 
                    Message = $"Error getting cart count: {ex.Message}" 
                };
            }
        }
    }
}
