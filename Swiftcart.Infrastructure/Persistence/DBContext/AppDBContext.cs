using Microsoft.EntityFrameworkCore;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Infrastructure.Persistence
{
    public class AppDBContext : DbContext
    {
        public DbSet<Category> categories { get; set; }
        public DbSet<Product> Products { get; set; }

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
