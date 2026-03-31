using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Core.Entities.Orders
{
    public class OrderItem : IdsEntity
    {
        public virtual Order Order { get; private set; } = null!;
        public virtual Product Product { get; private set; } = null!;

        public int Quantity { get; private set; }

        public decimal PriceAtPurchase { get; private set; }

        protected OrderItem() { }

        public OrderItem(Product product, int quantity) : base()
        {
            Product = product;
            Quantity = quantity;
            PriceAtPurchase = product.Price;
        }

        public decimal TotalPrice => PriceAtPurchase * Quantity;
    }
}