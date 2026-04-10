using MediatR;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Cart.GetCartCount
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
