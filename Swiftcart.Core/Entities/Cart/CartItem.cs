using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.BaseEntities;
namespace SwiftCart.Core.Entities.Cart
{
    public class CartItem : IdsEntity
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Product.Price * Quantity;
    }
}