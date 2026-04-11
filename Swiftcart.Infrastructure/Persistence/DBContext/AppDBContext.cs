using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Common;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Orders;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.Products.Comments;
using SwiftCart.Core.Entities.Products.Comments;
using SwiftCart.Core.Entities.SubscribeOffers;
using SwiftCart.Core.Entities.WishList;
using SwiftCart.Infrastructure.Persistence.SeedData;

namespace SwiftCart.Infrastructure.Persistence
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
