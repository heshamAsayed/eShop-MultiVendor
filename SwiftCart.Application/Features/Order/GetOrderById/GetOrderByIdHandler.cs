using MediatR;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Orders;

namespace SwiftCart.Application.Features.Order.GetOrderById
{
    /// <summary>
    /// Handler ?????? ??? ?????? ????? ?????
    /// </summary>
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
