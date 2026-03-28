
using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Statics;

namespace SwiftCart.Core.Entities.Orders
{
    public class Order : IdsEntity
    {
        //public User userid { get; set; }
        public List<OrderItem> Items { get; set; }
        public decimal TotalPrice => Items.Sum(i=> i.TotalPrice);
        public DateTime CrateAt { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public bool IsPaid { get; set; } = false;
    }
}
