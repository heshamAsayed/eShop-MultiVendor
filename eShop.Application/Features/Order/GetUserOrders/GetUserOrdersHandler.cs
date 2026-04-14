using MediatR;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces.Orders;

namespace eShop.Application.Features.Order.GetUserOrders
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
