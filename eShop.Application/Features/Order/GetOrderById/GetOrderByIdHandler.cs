using MediatR;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces.Orders;

namespace eShop.Application.Features.Order.GetOrderById
{

    public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, ServiceResponse<GetOrderDto>>
    {
        private readonly IOrderService _orderService;

        public GetOrderByIdHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<ServiceResponse<GetOrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.OrderId))
                    return new ServiceResponse<GetOrderDto>
                    {
                        IsSuccess = false,
                        Message = "Order ID is required"
                    };

                var result = await _orderService.GetOrderByIdAsync(request.OrderId);
                return result;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<GetOrderDto>
                {
                    IsSuccess = false,
                    Message = $"Error getting order: {ex.Message}"
                };
            }
        }
    }
}
