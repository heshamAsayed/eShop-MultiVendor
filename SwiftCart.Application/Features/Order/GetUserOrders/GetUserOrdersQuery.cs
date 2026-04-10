using MediatR;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Order.GetUserOrders
{
    /// <summary>
    /// Query ?????? ??? ?????? ????????
    /// </summary>
    public class GetUserOrdersQuery : IRequest<ServiceResponse<IEnumerable<GetOrderDto>>>
    {
        public string UserId { get; set; }

        public GetUserOrdersQuery(string userId)
        {
            UserId = userId;
        }
    }
}
