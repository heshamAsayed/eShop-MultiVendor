using MediatR;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Orders;

namespace SwiftCart.Application.Features.Order.CreateOrder
{
    /// <summary>
    /// Handler ?????? ????? ?????
    /// </summary>
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, ServiceResponse<GetOrderDto>>
    {
        private readonly IOrderService _orderService;

        public CreateOrderHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<ServiceResponse<GetOrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.OrderDto == null)
                    return new ServiceResponse<GetOrderDto>
                    {
                        IsSuccess = false,
                        Message = "Order data is required"
                    };

                var result = await _orderService.CreateOrderAsync(request.UserId, request.OrderDto);
                return result;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<GetOrderDto>
                {
                    IsSuccess = false,
                    Message = $"Error creating order: {ex.Message}"
                };
            }
        }
    }
}
