
using SwiftCart.Core.Entities.BaseEntities;
using SwiftCart.Core.Entities.Products;
namespace SwiftCart.Core.Entities.WishList
{
    public class Wishlist : IdsEntity
    {
        // public string UserId { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
        public bool IsAvailable => Products.Any(p => p.Stock > 0);
    }
}