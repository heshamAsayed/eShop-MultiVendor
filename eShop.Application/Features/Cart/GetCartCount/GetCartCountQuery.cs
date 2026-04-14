using MediatR;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Cart.GetCartCount
{
    /// <summary>
    /// Query ????? ??? ??????? ?? ?????
    /// </summary>
    public class GetCartCountQuery : IRequest<ServiceResponse<int>>
    {
        public string UserId { get; set; }

        public GetCartCountQuery(string userId)
        {
            UserId = userId;
        }
    }
}
