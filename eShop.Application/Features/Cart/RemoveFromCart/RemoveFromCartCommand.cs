using MediatR;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Cart.RemoveFromCart
{
    public class RemoveFromCartCommand : IRequest<ServiceResponse<bool>>
    {
        public string UserId { get; set; }
        public string ProductId { get; set; }

        public RemoveFromCartCommand(string userId, string productId)
        {
            UserId = userId;
            ProductId = productId;
        }
    }
}
