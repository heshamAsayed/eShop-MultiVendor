using MediatR;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Order.GetOrderById
{
    /// <summary>
    /// Query ?????? ??? ?????? ????? ?????
    /// </summary>
    public class GetOrderByIdQuery : IRequest<ServiceResponse<GetOrderDto>>
    {
        public string OrderId { get; set; }

        public GetOrderByIdQuery(string orderId)
        {
            OrderId = orderId;
        }
    }
}
