using AutoMapper;
using Microsoft.EntityFrameworkCore;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Response;
using eShop.Application.DTOs.Vendor;
using eShop.Application.Services.Interfaces.Orders;
using eShop.Core.Entities.Orders;
using eShop.Core.Interfaces;
using eShop.Core.Statics;

namespace eShop.Application.Services.Implementation.Orders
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


                if (orderDto.Items != null && orderDto.Items.Any())
                {
                    var stockCheckError = await ValidateStockBeforeOrderAsync(orderDto.Items);
                    if (stockCheckError != null)
                        return ServiceResponse<GetOrderDto>.Failure(stockCheckError);
                }

                var orderItems = new List<OrderItem>();
                foreach (var item in orderDto.Items)
                {
                    var product = await _unitOfWork.Products.GetByIDAsync(item.ProductId);
                    if (product == null)
                        return ServiceResponse<GetOrderDto>.Failure($"Product with ID '{item.ProductId}' not found");

                    orderItems.Add(new OrderItem(string.Empty, product, item.Quantity));
                }

                var order = new Order(userId, user, orderItems);
                order.ShippingAddress = orderDto.ShippingAddress;
                order.PaymentMethodName = orderDto.PaymentMethodName;
                order.PaymentInvoiceNumber = orderDto.PaymentInvoiceNumber;
                order.PaymentInvoiceId = orderDto.PaymentInvoiceId;
                order.PaymentInvoiceKey = orderDto.PaymentInvoiceKey;
                order.PaymentReferenceCode = orderDto.PaymentReferenceCode;
                order.PaymentReferenceQrCode = orderDto.PaymentReferenceQrCode;
                order.PaymentReferenceExpiresAt = orderDto.PaymentReferenceExpiresAt;

                if (!string.IsNullOrWhiteSpace(orderDto.Status)
                    && Enum.TryParse<OrderStatus>(orderDto.Status, true, out var requestedStatus))
                {
                    order.UpdateStatus(requestedStatus);
                }

                await _unitOfWork.Orders.AddAsync(order);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                {
                    if (order.IsPaid && orderDto.Items != null && orderDto.Items.Any())
                    {
                        await UpdateProductStockAfterOrderAsync(order.Id, orderDto.Items);
                    }

                    return ServiceResponse<GetOrderDto>.Success(_mapper.Map<GetOrderDto>(order), "Order created successfully");
                }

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
                var orders = await _unitOfWork.Orders.GetAllWithQueryAsync(q =>
                    q.Include(o => o.orderItems).ThenInclude(oi => oi.Product)
                        .Where(o => o.Id == id));
                var order = orders?.FirstOrDefault();
                if (order == null)
                    return ServiceResponse<GetOrderDto>.Failure("Order not found");

                return ServiceResponse<GetOrderDto>.Success(_mapper.Map<GetOrderDto>(order));
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetOrderDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetOrderDto>> GetOrderByInvoiceNumberAsync(string invoiceNumber)
        {
            try
            {
                var orders = await _unitOfWork.Orders.GetAllWithQueryAsync(q =>
                    q.Include(o => o.orderItems).ThenInclude(oi => oi.Product)
                        .Where(o => o.PaymentInvoiceNumber == invoiceNumber));
                var order = orders?.FirstOrDefault();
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
                var orders = await _unitOfWork.Orders.GetAllWithQueryAsync(q =>
                    q.Include(o => o.orderItems)
                        .Where(o => o.UserId == userId)
                        .OrderByDescending(o => o.CreatedAt));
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

        public async Task<ServiceResponse<GetOrderDto>> ConfirmPaymentAsync(string? orderId, string? invoiceNumber)
        {
            try
            {
                Order? order = null;

                if (!string.IsNullOrWhiteSpace(orderId))
                {
                    var ordersById = await _unitOfWork.Orders.GetAllWithQueryAsync(q =>
                        q.Include(o => o.orderItems).ThenInclude(oi => oi.Product)
                            .Where(o => o.Id == orderId));
                    order = ordersById?.FirstOrDefault();
                }

                if (order == null && !string.IsNullOrWhiteSpace(invoiceNumber))
                {
                    var ordersByInvoice = await _unitOfWork.Orders.GetAllWithQueryAsync(q =>
                        q.Include(o => o.orderItems).ThenInclude(oi => oi.Product)
                            .Where(o => o.PaymentInvoiceNumber == invoiceNumber));
                    order = ordersByInvoice?.FirstOrDefault();
                }

                if (order == null)
                    return ServiceResponse<GetOrderDto>.Failure("Order not found");

                if (!order.IsPaid)
                {
                    order.MarkAsPaid();
                    _unitOfWork.Orders.UpdateAsync(order);
                    await _unitOfWork.CommitChangeAsync();

                    var orderItems = order.orderItems.Select(i => new CreateOrderItemDto
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        Price = i.PriceItem
                    }).ToList();

                    await UpdateProductStockAfterOrderAsync(order.Id, orderItems);
                }

                return ServiceResponse<GetOrderDto>.Success(_mapper.Map<GetOrderDto>(order), "Payment confirmed successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetOrderDto>.Failure($"Error: {ex.Message}");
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

        public async Task<ServiceResponse<IEnumerable<VendorOrderSummaryDto>>> GetVendorOrdersAsync(string vendorUserId)
        {
            try
            {
                var vendors = await _unitOfWork.VendorProfiles.GetAllWithIncludesAsync(v => v.User);
                var vendor = vendors?.FirstOrDefault(v => v.User.Id == vendorUserId);
                if (vendor == null)
                    return ServiceResponse<IEnumerable<VendorOrderSummaryDto>>.Failure("Vendor profile not found");

                var orders = await _unitOfWork.Orders.GetAllWithQueryAsync(q =>
                    q.Include(o => o.orderItems)
                        .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Vendor)
                        .Where(o => o.orderItems.Any(oi => oi.Product.Vendor.Id == vendor.Id))
                        .OrderByDescending(o => o.CreatedAt));

                if (orders == null || !orders.Any())
                    return ServiceResponse<IEnumerable<VendorOrderSummaryDto>>.Success(
                        new List<VendorOrderSummaryDto>(), "No orders found");

                var dtos = new List<VendorOrderSummaryDto>();
                foreach (var order in orders)
                {
                    var dto = _mapper.Map<VendorOrderSummaryDto>(order);
                    var lines = order.orderItems
                        .Where(oi => oi.Product != null && oi.Product.Vendor.Id == vendor.Id)
                        .ToList();
                    dto.VendorLines = _mapper.Map<List<VendorOrderLineDto>>(lines);
                    dtos.Add(dto);
                }

                return ServiceResponse<IEnumerable<VendorOrderSummaryDto>>.Success(dtos, "Orders retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<VendorOrderSummaryDto>>.Failure($"Error: {ex.Message}");
            }
        }

        // ============================================================
        // ✅ NEW PRIVATE: التحقق من الـ Stock قبل إنشاء الأوردر
        // يتحقق من كل المنتجات قبل ما يعمل أي تعديل
        // Returns: null لو كل حاجة تمام، أو string بالـ error message
        // ============================================================
        private async Task<string?> ValidateStockBeforeOrderAsync(List<CreateOrderItemDto> items)
        {
            foreach (var item in items)
            {
                var product = await _unitOfWork.Products.GetByIDAsync(item.ProductId);
                if (product == null)
                    return $"Product with ID '{item.ProductId}' not found";

                if (product.IsDeleted)
                    return $"Product '{product.Name}' is no longer available";

                if (product.Stock < item.Quantity)
                    return $"Insufficient stock for '{product.Name}'. " +
                           $"Available: {product.Stock}, Requested: {item.Quantity}";
            }
            return null; // ✅ كل المنتجات عندها stock كافي
        }

        // ============================================================
        // ✅ NEW PRIVATE: تقليل الـ Stock وزيادة الـ Sold بعد الأوردر
        // بيستخدم Product.ReduceStock() الموجودة في الـ Entity
        // (ReduceStock تزيد Sold تلقائياً)
        // ============================================================
        private async Task UpdateProductStockAfterOrderAsync(string orderId, List<CreateOrderItemDto> items)
        {
            foreach (var item in items)
            {
                var product = await _unitOfWork.Products.GetByIDAsync(item.ProductId);
                if (product == null) continue;

                // ✅ Product.ReduceStock() بتقلل الـ Stock وبتزود الـ Sold
                product.ReduceStock(item.Quantity);
                _unitOfWork.Products.UpdateAsync(product);
            }

            // ✅ Save all product stock updates in one commit
            await _unitOfWork.CommitChangeAsync();
        }
    }
}
