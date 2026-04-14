using MediatR;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Order.GetUserOrders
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
