using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using eShop.Core.Entities.Carts;
using eShop.Core.Entities.Categories;
using eShop.Core.Entities.Common;
using eShop.Core.Entities.Identity;
using eShop.Core.Entities.Orders;
using eShop.Core.Entities.Products;
using eShop.Core.Entities.Products.Comments;
using eShop.Core.Entities.Products.Comments;
using eShop.Core.Entities.SubscribeOffers;
using eShop.Core.Entities.WishList;
using eShop.Infrastructure.Persistence.SeedData;

namespace eShop.Infrastructure.Persistence
{
    public class AppDBContext : IdentityDbContext<ApplicationUser>
    {
        // Product And Category 
        public DbSet<Category> categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductItem> ProductsItems { get; set; }
        public DbSet<Specifications> Specifications { get; set; }
        public DbSet<Resources> Resources { get; set; }
        
        // Reviews
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ReviewReply> ReviewReplies { get; set; }
        // Shopping Cart
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        // WishList
        public DbSet<Wishlist> WishLists { get; set; }

        // Orders
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // Offers And Subscriptions
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Subscribe> Subscribes { get; set; }

        // Role / Vendor Profile 
        public DbSet<VendorProfile> VendorProfiles { get; set; }

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed For Roles 
            modelBuilder.SeedRoles();

            // Configurations - Apply all configurations from the assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);
        }
    }
}
