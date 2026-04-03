using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.WishList;

namespace SwiftCart.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<Product> Products { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Cart> Carts { get; }
        IGenericRepository<ApplicationUser> users { get; }
        IGenericRepository<CartItem> CartItems { get; }
        IGenericRepository<Wishlist> Wishlists { get; }


        Task<int> CommitChangeAsync();

    }
}
