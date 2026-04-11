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
            builder.HasKey(t => t.Id);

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
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(u => u.Wishlist)
                .WithOne(w => w.User)
                .HasForeignKey<Wishlist>("UserId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.OwnsMany(u => u.RefreshTokens, rt =>
            {
                rt.ToTable("UserRefreshTokens");
                rt.WithOwner().HasForeignKey("UserId");
                rt.Property<string>("Id").ValueGeneratedOnAdd();
                rt.HasKey("Id");

                rt.Property(t => t.Token).IsRequired().HasMaxLength(500);
                rt.Property(t => t.Created).IsRequired();
                rt.Property(t => t.Expires).IsRequired();
            });
            //builder.Navigation(u => u.RefreshTokens)
            //    .UsePropertyAccessMode(PropertyAccessMode.Field);

            // VendorProfile ↔ User: configured only in VendorProfileConfiguration
            // (HasForeignKey(v => v.Id) mapped to UserId column). Do not add a second
            // HasForeignKey<VendorProfile>("UserId") here — it creates a shadow FK and UserId1.
        }
    }
}