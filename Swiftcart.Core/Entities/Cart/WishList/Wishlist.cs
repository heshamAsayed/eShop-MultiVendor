
using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Products;
namespace SwiftCart.Core.Entities.WishList
{
    public class Wishlist : IdsEntity
    {
        public ApplicationUser User { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public bool IsAvailable => Products.Any(p => p.Stock > 0);
        protected Wishlist() { }
        public Wishlist(ApplicationUser user) : base()
        {
            User = user;
        }

        public void AddProduct(Product product)
        {
            if (product.Stock > 0)
            {
                throw new InvalidOperationException("The product is Availabe.");
            }

            var existingProduct = Products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct == null)
            {
                Products.Add(product);
            }
            else
            {
                Products.Remove(existingProduct);
            }
        }

    }
}