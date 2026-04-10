using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Carts;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Carts
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Ignore(c => c.TotalPrice);

            // Navigate Property
            builder.HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.CartItems)
                .WithOne(i => i.Cart)
                .HasForeignKey("CartId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            //builder.Metadata.FindNavigation(nameof(Cart.CartItems))!
            //    .SetPropertyAccessMode(PropertyAccessMode.Field);

            // Indexes
            builder.HasIndex("UserId")
                    .IsUnique();
        }
    }
}
