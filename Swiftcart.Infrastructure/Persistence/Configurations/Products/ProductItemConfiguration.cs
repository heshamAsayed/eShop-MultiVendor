using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Products
{
    public class ProductItemConfiguration : IEntityTypeConfiguration<ProductItem>
    {
        public void Configure(EntityTypeBuilder<ProductItem> builder)
        {
            builder.HasKey(pi => pi.Id);

            builder.Property(pi => pi.Color)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(pi => pi.Size)
                .HasMaxLength(50)
                .IsRequired();

            // Navigation to Product
            builder.HasOne(pi => pi.Product)
                .WithMany(p => p.ProductItems)
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Restrict);

            // Many Images
            builder.HasMany(pi => pi.Images)
                .WithMany();

            // Indexes
            builder.HasIndex("ProductId");
        }
    }
}
