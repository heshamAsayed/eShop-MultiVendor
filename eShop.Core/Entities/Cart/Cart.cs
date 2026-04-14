using eShop.Core.Entities.Common;
using eShop.Core.Entities.Identity;
using eShop.Core.Entities.Products;
namespace eShop.Core.Entities.Carts
{
    public class Cart : IdsEntity
    {
        public ApplicationUser User { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }

        public decimal TotalPrice => CartItems?.Sum(i => i.TotalPrice) ?? 0;


        protected Cart() { CartItems = new List<CartItem>(); }
        public Cart(ApplicationUser user) : base()
        {
            User = user;
            CartItems = new List<CartItem>();
        }

        public void AddItem(Product product, int quantity = 1)
        {
            var existingItem = CartItems.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.IncreaseQuantity(quantity);
            }
            else
            {
                CartItems.Add(new CartItem(product, this, quantity));
            }
        }

        public void DeleteItem(Product product)
        {
            var existingItem = CartItems.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existingItem != null)
            {
                CartItems.Remove(existingItem);
            }
        }
        public void UpdateQuantity(int quantity, Product product)
        {
            var existingItem = CartItems.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existingItem == null)
                AddItem(product);
            else
            {
                if (quantity > 0)
                    existingItem.IncreaseQuantity(quantity);
                else if (quantity < 0)
                    existingItem.DecreaseQuantity(quantity);
            }

        }
    }
}