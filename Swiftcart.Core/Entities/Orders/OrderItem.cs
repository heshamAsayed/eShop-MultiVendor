using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.BaseEntities;
namespace SwiftCart.Core.Entities.Orders
{
    public class OrderItem : IdsEntity
    {
        public Order Order { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Product.Price * Quantity;
    }
}