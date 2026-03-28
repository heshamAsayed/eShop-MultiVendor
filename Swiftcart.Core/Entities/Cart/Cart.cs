using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.BaseEntities;
namespace SwiftCart.Core.Entities.Cart
{
    public class Cart : IdsEntity
    {
        // public string UserId { get; set; }
        public Product ProductID { get; set; }
        public int Quantity { get; set; } = 0 ;
        public decimal TotalPrice { get; set; }
        // public decimal TotalPrice { get; set; } = ProductID.Price * Quantity;
        // public List<CartItem> Items { get; set; } = new List<CartItem>();
        public void AddToCart(Product product, int quantity)
        {
            ProductID = product;
            Quantity += quantity;
            TotalPrice = ProductID.Price * Quantity;
        }
    }
}