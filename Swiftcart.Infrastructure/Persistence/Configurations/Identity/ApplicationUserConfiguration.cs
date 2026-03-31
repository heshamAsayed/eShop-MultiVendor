using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.WishList;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Identity
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("User");

            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            // Navigation Properties 
            builder.HasOne(u => u.Cart)
                .WithOne(c => c.User)
                .HasForeignKey<Cart>("UserId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(u => u.Wishlist)
                .WithOne(w => w.User)
                .HasForeignKey<Wishlist>("UserId")
                .OnDelete(DeleteBehavior.Cascade);

            //builder.HasMany(u => u.Orders)
            //    .WithOne(o => o.User)
            //    .HasForeignKey("UserId")
            //    .OnDelete(DeleteBehavior.Restrict);

            //builder.HasMany(u => u.Reviews)
            //    .WithOne(r => r.User)
            //    .HasForeignKey("UserId")
            //    .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(u => u.VendorProfile)
                .WithOne(vp => vp.User)
                .HasForeignKey<VendorProfile>("UserId")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}