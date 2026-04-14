using eShop.Core.Entities.Carts;
using eShop.Core.Entities.Categories;
using eShop.Core.Entities.Identity;
using eShop.Core.Entities.Orders;
using eShop.Core.Entities.Products;
using eShop.Core.Entities.Products.Comments;
using eShop.Core.Entities.SubscribeOffers;
using eShop.Core.Entities.WishList;

namespace eShop.Core.Interfaces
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
