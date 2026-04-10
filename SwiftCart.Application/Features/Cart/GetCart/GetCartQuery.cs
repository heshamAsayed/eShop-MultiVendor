using MediatR;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Cart.GetCart
{
    /// <summary>
    /// Query ?????? ??? ?????
    /// </summary>
    public class GetCartQuery : IRequest<ServiceResponse<GetCartDto>>
    {
        public string UserId { get; set; }

        public GetCartQuery(string userId)
        {
            UserId = userId;
        }
    }
}
