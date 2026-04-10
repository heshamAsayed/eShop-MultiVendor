using MediatR;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.Orders;

namespace SwiftCart.Application.Features.Profile.GetOrdersStats
{
    /// <summary>
    /// Handler ?????? ??? ???????? ????????
    /// </summary>
    public class GetOrdersStatsHandler : IRequestHandler<GetOrdersStatsQuery, ServiceResponse<object>>
    {
        private readonly IUserService _userService;
        private readonly IOrderService _orderService;

        public GetOrdersStatsHandler(
            IUserService userService,
            IOrderService orderService)
        {
            _userService = userService;
            _orderService = orderService;
        }

        public async Task<ServiceResponse<object>> Handle(GetOrdersStatsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userResult = await _userService.GetUserByIdAsync(request.UserId);
                if (!userResult.IsSuccess || userResult.Data == null)
                    return new ServiceResponse<object>
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };

                var user = userResult.Data;
                var ordersResponse = await _orderService.GetUserOrdersAsync(user.Id.ToString());

                if (!ordersResponse.IsSuccess)
                    return new ServiceResponse<object>
                    {
                        IsSuccess = false,
                        Message = ordersResponse.Message
                    };

                var orders = ordersResponse.Data?.ToList() ?? new List<DTOs.Orders.GetOrderDto>();

                if (user.VendorProfile != null)
                {
                    // Vendor Stats
                    var vendorStats = new
                    {
                        vendorName = user.VendorProfile.StoreName,
                        totalOrders = orders.Count,
                        totalOrderAmount = orders.Sum(o => o.TotalAmount),
                        paidOrders = orders.Count(o => o.IsPaid),
                        pendingOrders = orders.Count(o => !o.IsPaid),
                        ordersByStatus = orders.GroupBy(o => o.Status)
                            .Select(g => new { status = g.Key, count = g.Count() })
                            .ToList()
                    };

                    return new ServiceResponse<object>
                    {
                        IsSuccess = true,
                        Data = vendorStats
                    };
                }
                else
                {
                    // Regular User Stats
                    var userStats = new
                    {
                        userId = user.Id,
                        totalOrders = orders.Count,
                        totalSpent = orders.Sum(o => o.TotalAmount),
                        paidOrders = orders.Count(o => o.IsPaid),
                        pendingOrders = orders.Count(o => !o.IsPaid),
                        ordersByStatus = orders.GroupBy(o => o.Status)
                            .Select(g => new { status = g.Key, count = g.Count() })
                            .ToList()
                    };

                    return new ServiceResponse<object>
                    {
                        IsSuccess = true,
                        Data = userStats
                    };
                }
            }
            catch (Exception ex)
            {
                return new ServiceResponse<object>
                {
                    IsSuccess = false,
                    Message = $"Error getting orders stats: {ex.Message}"
                };
            }
        }
    }
}
