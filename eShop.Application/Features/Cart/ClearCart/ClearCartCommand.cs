using MediatR;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Cart.ClearCart
{
    /// <summary>
    /// Command ???? ????? ???????
    /// </summary>
    public class ClearCartCommand : IRequest<ServiceResponse<bool>>
    {
        public string UserId { get; set; }

        public ClearCartCommand(string userId)
        {
            UserId = userId;
        }
    }
}
