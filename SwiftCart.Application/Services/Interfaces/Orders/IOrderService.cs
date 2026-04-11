using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.Vendor;

namespace SwiftCart.Application.Services.Interfaces.Orders
{
    public interface IOrderService
    {
        Task<ServiceResponse<GetOrderDto>> CreateOrderAsync(string userId, CreateOrderDto orderDto);
        Task<ServiceResponse<GetOrderDto>> GetOrderByIdAsync(string id);
        Task<ServiceResponse<IEnumerable<GetOrderDto>>> GetUserOrdersAsync(string userId);
        Task<ServiceResponse<IEnumerable<GetOrderDto>>> GetAllOrdersAsync();
        Task<ServiceResponse<GetOrderDto>> UpdateOrderStatusAsync(string orderId, string status);
        Task<ServiceResponse<bool>> MarkOrderAsPaidAsync(string orderId);
        Task<ServiceResponse<bool>> DeleteOrderAsync(string orderId);
        Task<ServiceResponse<IEnumerable<VendorOrderSummaryDto>>> GetVendorOrdersAsync(string vendorUserId);
    }
}
