using MediatR;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Order.GetOrderById
{

    public class GetOrderByIdQuery : IRequest<ServiceResponse<GetOrderDto>>
    {
        public string OrderId { get; set; }

        public GetOrderByIdQuery(string orderId)
        {
            OrderId = orderId;
        }
    }
}
