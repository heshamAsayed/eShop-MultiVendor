using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Products;
namespace SwiftCart.Core.Entities.Carts
{
    public class CartItem : IdsEntity
    {

        public Product Product { get; set; }
        public Cart Cart { get; set; }
        public int Quantity { get; set; }



        protected CartItem() { }
        public CartItem(Product product, Cart cart, int number) : base()
        {
            Product = product;
            Quantity = number;
            Cart = cart;
        }


        public void IncreaseQuantity(int quantity)
        {
            if (quantity < 1)
                throw new ArgumentException("Quantity must be at least 1.");
            if (Quantity + quantity > Product.Stock)
                throw new ArgumentException("Quantity cannot exceed available stock.");
            if (Quantity < 0)
                throw new ArgumentException("Error in Product Data");
            Quantity += quantity;
        }
        public void DecreaseQuantity(int quantity)
        {
            if (Quantity < 1)
                throw new Exception("Error in Product Data");
            if (Quantity - quantity > Product.Stock)


                Quantity -= quantity;
        }
        public decimal TotalPrice => Product.Price * Quantity;


    }
}