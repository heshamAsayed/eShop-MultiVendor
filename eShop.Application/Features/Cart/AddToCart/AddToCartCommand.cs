using MediatR;
using eShop.Application.DTOs.Carts;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Cart.AddToCart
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
