using MediatR;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Orders;

namespace SwiftCart.Application.Features.Order.GetUserOrders
{
    /// <summary>
    /// Handler ?????? ??? ?????? ????????
    /// </summary>
    public class GetUserOrdersHandler : IRequestHandler<GetUserOrdersQuery, ServiceResponse<IEnumerable<GetOrderDto>>>
    {
        private readonly IOrderService _orderService;

        public GetUserOrdersHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<ServiceResponse<IEnumerable<GetOrderDto>>> Handle(GetUserOrdersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _orderService.GetUserOrdersAsync(request.UserId);
                return result;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<IEnumerable<GetOrderDto>>
                {
                    IsSuccess = false,
                    Message = $"Error getting user orders: {ex.Message}"
                };
            }
        }
    }
}
