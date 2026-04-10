using MediatR;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Cart.RemoveFromCart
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
