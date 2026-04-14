using Microsoft.EntityFrameworkCore;
using eShop.Core.Entities.Carts;
using eShop.Core.Entities.Categories;
using eShop.Core.Entities.Identity;
using eShop.Core.Entities.Orders;
using eShop.Core.Entities.Products;
using eShop.Core.Entities.Products.Comments;
using eShop.Core.Entities.SubscribeOffers;
using eShop.Core.Entities.WishList;
using eShop.Core.Interfaces;
using eShop.Infrastructure.Persistence;

namespace eShop.Infrastructure.Repositories.Common
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _context;
        public IGenericRepository<Product> Products { get; }
        public IGenericRepository<Category> Categories { get; }
        public IGenericRepository<Cart> Carts { get; }
        public IGenericRepository<CartItem> CartItems { get; }
        public IGenericRepository<ApplicationUser> users { get; }
        public IGenericRepository<Wishlist> Wishlists { get; }
        public IGenericRepository<Order> Orders { get; }
        public IGenericRepository<OrderItem> OrderItems { get; }
        public IGenericRepository<Review> Reviews { get; }
        public IGenericRepository<ReviewReply> ReviewReplies { get; }
        public IGenericRepository<Offer> Offers { get; }
        public IGenericRepository<Subscribe> Subscribes { get; }
        public IGenericRepository<VendorProfile> VendorProfiles { get; }
        public IGenericRepository<ProductItem> ProductItems { get; }
        public IGenericRepository<Specifications> Specifications { get; }

        public UnitOfWork(AppDBContext context)
        {
            _context = context;
            Products = new GenericRepository<Product>(context);
            Categories = new GenericRepository<Category>(context);
            Carts = new GenericRepository<Cart>(context);
            CartItems = new GenericRepository<CartItem>(context);
            Wishlists = new GenericRepository<Wishlist>(context);
            users = new GenericRepository<ApplicationUser>(context);
            Orders = new GenericRepository<Order>(context);
            OrderItems = new GenericRepository<OrderItem>(context);
            Reviews = new GenericRepository<Review>(context);
            ReviewReplies = new GenericRepository<ReviewReply>(context);
            Offers = new GenericRepository<Offer>(context);
            Subscribes = new GenericRepository<Subscribe>(context);
            VendorProfiles = new GenericRepository<VendorProfile>(context);
            ProductItems = new GenericRepository<ProductItem>(context);
            Specifications = new GenericRepository<Specifications>(context);
        }

        public async Task<int> CommitChangeAsync()
        {
            int result = await _context.SaveChangesAsync();
            return result;
        }
        public async Task<ApplicationUser?> GetUserWithCartAsync(string userId)
        {
            return await _context.Users
                .Include(u => u.Cart)
                    .ThenInclude(c => c.CartItems)
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p.Thumbnail)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

    }
}
