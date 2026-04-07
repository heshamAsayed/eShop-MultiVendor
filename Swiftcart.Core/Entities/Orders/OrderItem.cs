using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Core.Entities.Orders
{
    public class OrderItem : IdsEntity
    {
        public string OrderId { get; set; } = string.Empty;
        public virtual Order Order { get; set; } = null!;

        public string ProductId { get; set; } = string.Empty;
        public virtual Product Product { get; set; } = null!;

        public decimal PriceItem { get; set; }
        public int Quantity { get; set; }

        protected OrderItem() { }

        public OrderItem(string orderId, Product product, int quantity) : base()
        {
            OrderId = orderId;
            Product = product;
            ProductId = product.Id;
            Quantity = quantity;
            PriceItem = product.Price;
        }

        public decimal TotalPrice => PriceItem * Quantity;
    }
}
