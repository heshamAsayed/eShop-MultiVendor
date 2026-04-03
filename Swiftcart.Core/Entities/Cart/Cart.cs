using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Products;
namespace SwiftCart.Core.Entities.Carts
{
    public class Cart : IdsEntity
    {
        public ApplicationUser User { get; private set; }
        private readonly List<CartItem> _items = new List<CartItem>();
        public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();
        public decimal TotalPrice => _items.Sum(i => i.TotalPrice);


        protected Cart() { }
        public Cart(ApplicationUser user) : base()
        {
            User = user;
        }

        public void AddItem(Product product, int quantity = 1)
        {
            var existingItem = _items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.IncreaseQuantity(quantity);
            }
            else
            {
                _items.Add(new CartItem(product, this));
            }
        }

        public void DeleteItem(Product product)
        {
            var existingItem = _items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existingItem != null)
            {
                _items.Remove(existingItem);
            }
        }
        public void UpdateQuantity(int quantity, Product product)
        {
            var existingItem = _items.FirstOrDefault(i => i.Product.Id == product.Id);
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