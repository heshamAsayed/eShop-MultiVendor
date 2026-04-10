using MediatR;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Order.CreateOrder
{
    /// <summary>
    /// Command ?????? ????? ?????
    /// </summary>
    public class CreateOrderCommand : IRequest<ServiceResponse<GetOrderDto>>
    {
        public string UserId { get; set; }
        public CreateOrderDto OrderDto { get; set; }

        public CreateOrderCommand(string userId, CreateOrderDto orderDto)
        {
            UserId = userId;
            OrderDto = orderDto;
        }
    }
}
