using MediatR;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.Features.Cart.ClearCart
{
    /// <summary>
    /// Handler ???? ?????
    /// </summary>
    public class ClearCartHandler : IRequestHandler<ClearCartCommand, ServiceResponse<bool>>
    {
        private readonly ICartService _cartService;
        private readonly IUserService _userService;

        public ClearCartHandler(ICartService cartService, IUserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        public async Task<ServiceResponse<bool>> Handle(ClearCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // ?????? ??? ?????? ????????
                var userResult = await _userService.GetUserByIdAsync(request.UserId);
                if (!userResult.IsSuccess || userResult.Data == null)
                    return new ServiceResponse<bool> 
                    { 
                        IsSuccess = false, 
                        Message = "User not found" 
                    };

                var user = userResult.Data;

                // ?????? ??? ????? ???????
                var cartResponse = await _cartService.GetCartItems(user.Id.ToString());
                if (!cartResponse.IsSuccess)
                    return new ServiceResponse<bool> 
                    { 
                        IsSuccess = false, 
                        Message = cartResponse.Message 
                    };

                var items = cartResponse.Data?.ToList() ?? new List<GetCartItemDto>();

                // ??? ???? ???????
                foreach (var item in items)
                {
                    var cartDto = new GetCartDto
                    {
                        Id = user.Cart?.Id ?? string.Empty,
                        UserId = user.Id,
                        Items = items,
                        TotalPrice = items.Sum(x => x.TotalPrice)
                    };

                    var productDto = new DTOs.Product.GetProduct { Id = item.ProductId ?? string.Empty };
                    await _cartService.DeleteItem(productDto, cartDto);
                }

                return new ServiceResponse<bool> 
                { 
                    IsSuccess = true, 
                    Data = true,
                    Message = "Cart cleared successfully" 
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<bool> 
                { 
                    IsSuccess = false, 
                    Message = $"Error clearing cart: {ex.Message}" 
                };
            }
        }
    }
}
