using MediatR;
using eShop.Application.DTOs.Carts;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Cart.GetCart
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
