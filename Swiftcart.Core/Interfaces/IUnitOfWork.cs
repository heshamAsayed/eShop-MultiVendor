using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Orders;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.Products.Comments;
using SwiftCart.Core.Entities.SubscribeOffers;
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
        IGenericRepository<Order> Orders { get; }
        IGenericRepository<OrderItem> OrderItems { get; }
        IGenericRepository<Review> Reviews { get; }
        IGenericRepository<ReviewReply> ReviewReplies { get; }
        IGenericRepository<Offer> Offers { get; }
        IGenericRepository<Subscribe> Subscribes { get; }
        IGenericRepository<VendorProfile> VendorProfiles { get; }
        IGenericRepository<ProductItem> ProductItems { get; }
        IGenericRepository<Specifications> Specifications { get; }

        Task<ApplicationUser?> GetUserWithCartAsync(string userId);
        Task<int> CommitChangeAsync();
    }
}
