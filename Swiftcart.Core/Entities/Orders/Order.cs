using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Statics;

namespace SwiftCart.Core.Entities.Orders
{
    public class Order : IdsEntity
    {
        public virtual ApplicationUser User { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public OrderStatus Status { get; private set; } = OrderStatus.Pending;
        public bool IsPaid { get; private set; } = false;

        private readonly List<OrderItem> _items = new();
        public virtual IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        public decimal TotalAmount => _items.Sum(i => i.TotalPrice);

        protected Order() { }

        public Order(ApplicationUser user, List<OrderItem> items) : base()
        {
            if (items == null || !items.Any()) throw new ArgumentException("Order must have at least one item.");

            User = user;
            _items = items;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateStatus(OrderStatus newStatus) => Status = newStatus;
        public void MarkAsPaid() => IsPaid = true;
    }
}