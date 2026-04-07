using AutoMapper;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Orders;
using SwiftCart.Core.Entities.Orders;
using SwiftCart.Core.Interfaces;
using SwiftCart.Core.Statics;

namespace SwiftCart.Application.Services.Implementation.Orders
{
    public class OrderService(IUnitOfWork _unitOfWork, IMapper _mapper) : IOrderService
    {
        public async Task<ServiceResponse<GetOrderDto>> CreateOrderAsync(string userId, CreateOrderDto orderDto)
        {
            try
            {
                var user = await _unitOfWork.users.GetByIDAsync(userId);
                if (user == null)
                    return ServiceResponse<GetOrderDto>.Failure("User not found");

                var order = new Order(userId, user, new List<OrderItem>());
                order.ShippingAddress = orderDto.ShippingAddress;

                await _unitOfWork.Orders.AddAsync(order);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<GetOrderDto>.Success(_mapper.Map<GetOrderDto>(order), "Order created successfully");

                return ServiceResponse<GetOrderDto>.Failure("Failed to create order");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetOrderDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetOrderDto>> GetOrderByIdAsync(string id)
        {
            try
            {
                var order = await _unitOfWork.Orders.GetByIDAsync(id);
                if (order == null)
                    return ServiceResponse<GetOrderDto>.Failure("Order not found");

                return ServiceResponse<GetOrderDto>.Success(_mapper.Map<GetOrderDto>(order));
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetOrderDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetOrderDto>>> GetUserOrdersAsync(string userId)
        {
            try
            {
                var orders = await _unitOfWork.Orders.GetByPropertyAsync("UserId", userId);
                if (orders == null || !orders.Any())
                    return ServiceResponse<IEnumerable<GetOrderDto>>.Success(new List<GetOrderDto>(), "No orders found");

                return ServiceResponse<IEnumerable<GetOrderDto>>.Success(
                    _mapper.Map<IEnumerable<GetOrderDto>>(orders),
                    "Orders retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetOrderDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetOrderDto>>> GetAllOrdersAsync()
        {
            try
            {
                var orders = await _unitOfWork.Orders.GetAllAsync();
                if (orders == null || !orders.Any())
                    return ServiceResponse<IEnumerable<GetOrderDto>>.Success(new List<GetOrderDto>(), "No orders found");

                return ServiceResponse<IEnumerable<GetOrderDto>>.Success(
                    _mapper.Map<IEnumerable<GetOrderDto>>(orders),
                    "All orders retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetOrderDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetOrderDto>> UpdateOrderStatusAsync(string orderId, string status)
        {
            try
            {
                var order = await _unitOfWork.Orders.GetByIDAsync(orderId);
                if (order == null)
                    return ServiceResponse<GetOrderDto>.Failure("Order not found");

                if (Enum.TryParse<OrderStatus>(status, true, out var newStatus))
                {
                    order.UpdateStatus(newStatus);
                    _unitOfWork.Orders.UpdateAsync(order);
                    await _unitOfWork.CommitChangeAsync();

                    return ServiceResponse<GetOrderDto>.Success(_mapper.Map<GetOrderDto>(order), "Order status updated");
                }

                return ServiceResponse<GetOrderDto>.Failure("Invalid status");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetOrderDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> MarkOrderAsPaidAsync(string orderId)
        {
            try
            {
                var order = await _unitOfWork.Orders.GetByIDAsync(orderId);
                if (order == null)
                    return ServiceResponse<bool>.Failure("Order not found");

                order.MarkAsPaid();
                _unitOfWork.Orders.UpdateAsync(order);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Order marked as paid")
                    : ServiceResponse<bool>.Failure("Failed to mark order as paid");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteOrderAsync(string orderId)
        {
            try
            {
                var order = await _unitOfWork.Orders.GetByIDAsync(orderId);
                if (order == null)
                    return ServiceResponse<bool>.Failure("Order not found");

                await _unitOfWork.Orders.DeleteByIdAsync(orderId);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Order deleted successfully")
                    : ServiceResponse<bool>.Failure("Failed to delete order");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
