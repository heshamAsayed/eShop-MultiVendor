using eShop.Core.Entities.Common;
using eShop.Core.Entities.Identity;
using eShop.Core.Statics;

namespace eShop.Core.Entities.Orders
{
    public class Order : IdsEntity
    {
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser User { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.NotActived;
        public bool IsPaid { get; set; } = false;
        public string ShippingAddress { get; set; } = string.Empty;
        public string? PaymentMethodName { get; set; }
        public string? PaymentInvoiceNumber { get; set; }
        public string? PaymentInvoiceId { get; set; }
        public string? PaymentInvoiceKey { get; set; }
        public string? PaymentReferenceCode { get; set; }
        public string? PaymentReferenceQrCode { get; set; }
        public DateTime? PaymentReferenceExpiresAt { get; set; }
        public virtual ICollection<OrderItem> orderItems { get; set; } = new List<OrderItem>();

        public decimal TotalAmount => orderItems?.Sum(i => i.TotalPrice) ?? 0;
        public string OrderNumber { get; set; } = string.Empty;

        protected Order() { }

        public Order(string userId, ApplicationUser user, List<OrderItem> items) : base()
        {
            if (items == null || !items.Any()) 
                throw new ArgumentException("Order must have at least one item.");

            UserId = userId;
            User = user;
            orderItems = items;
            CreatedAt = DateTime.UtcNow;
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8)}";
        }

        public void UpdateStatus(OrderStatus newStatus) => Status = newStatus;
        public void MarkAsPaid()
        {
            IsPaid = true;
            Status = OrderStatus.Processing;
        }
    }
}
