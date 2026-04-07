using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.WishList;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Carts
{
    public class WishlistConfiguration : IEntityTypeConfiguration<Wishlist>
    {
        public void Configure(EntityTypeBuilder<Wishlist> builder)
        {
            builder.HasKey(w => w.Id);

            builder.Ignore(w => w.IsAvailable);

            // Navigation properties
            builder.HasOne(w => w.User)
                   .WithOne(u => u.Wishlist)
                   .HasForeignKey<Wishlist>("UserId")
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(w => w.Products)
                   .WithOne()
                   .IsRequired(false);
            //.UsingEntity<Dictionary<string, object>>(
            //     "WishlistProduct",
            //     j => j.HasOne<Product>().WithMany().HasForeignKey("ProductId").OnDelete(DeleteBehavior.Restrict),
            //     j => j.HasOne<Wishlist>().WithMany().HasForeignKey("WishlistId").OnDelete(DeleteBehavior.Restrict),
            //     j =>
            //     {
            //         j.ToTable("WishlistProducts");
            //         j.HasKey("WishlistId", "ProductId");
            //     });

            //Indexing
            builder.HasIndex("UserId").IsUnique();
        }
    }
}
