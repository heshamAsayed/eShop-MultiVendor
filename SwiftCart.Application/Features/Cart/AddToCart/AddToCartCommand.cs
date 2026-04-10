using MediatR;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Cart.AddToCart
{
    /// <summary>
    /// Command ?????? ???? ??? ?????
    /// </summary>
    public class AddToCartCommand : IRequest<ServiceResponse<GetCartDto>>
    {
        public string UserId { get; set; }
        public string ProductId { get; set; }

        public AddToCartCommand(string userId, string productId)
        {
            UserId = userId;
            ProductId = productId;
        }
    }
}
