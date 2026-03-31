using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Carts;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Carts
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(ci => ci.Id);

            builder.Property(ci => ci.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Ignore(ci => ci.TotalPrice);


            // Navigation properties
            builder.HasOne(ci => ci.Product)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey("CartId")
                .OnDelete(DeleteBehavior.Cascade);

            // Indexing
            builder.HasIndex("CartId");
            builder.HasIndex("ProductId");

        }
    }
}
