using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.Vendor;

namespace eShop.Application.Services.Interfaces.Orders
{
    public interface IOrderService
    {
        Task<ServiceResponse<GetOrderDto>> CreateOrderAsync(string userId, CreateOrderDto orderDto);
        Task<ServiceResponse<GetOrderDto>> GetOrderByIdAsync(string id);
        Task<ServiceResponse<GetOrderDto>> GetOrderByInvoiceNumberAsync(string invoiceNumber);
        Task<ServiceResponse<IEnumerable<GetOrderDto>>> GetUserOrdersAsync(string userId);
        Task<ServiceResponse<IEnumerable<GetOrderDto>>> GetAllOrdersAsync();
        Task<ServiceResponse<GetOrderDto>> UpdateOrderStatusAsync(string orderId, string status);
        Task<ServiceResponse<bool>> MarkOrderAsPaidAsync(string orderId);
        Task<ServiceResponse<GetOrderDto>> ConfirmPaymentAsync(string? orderId, string? invoiceNumber);
        Task<ServiceResponse<bool>> DeleteOrderAsync(string orderId);
        Task<ServiceResponse<IEnumerable<VendorOrderSummaryDto>>> GetVendorOrdersAsync(string vendorUserId);
    }
}
