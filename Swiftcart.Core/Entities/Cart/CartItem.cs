using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Products;
namespace SwiftCart.Core.Entities.Carts
{
    public class CartItem : IdsEntity
    {

        public Product Product { get; private set; } = null!;
        public Cart Cart { get; private set; } = null!;
        public int Quantity { get; private set; }



        protected CartItem() { }
        public CartItem(Product product, int quantity, Cart cart) : base()
        {
            Product = product;
            Quantity = quantity;
            Cart = cart;
        }



        public void UpdateQuantity(int quantity)
        {
            if (quantity < 1)
                throw new ArgumentException("Quantity must be at least 1.");
            if (Quantity + quantity > Product.Stock)
                throw new ArgumentException("Quantity cannot exceed available stock.");
            if (Quantity < 0)
                throw new ArgumentException("Error in Product Data");
            Quantity += quantity;
        }
        public decimal TotalPrice => Product.Price * Quantity;


    }
}