using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Products
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Primary Key
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(p => p.ThumbnailUrl)
                .HasMaxLength(500);

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.Stock)
                .IsRequired();

            builder.Property(p => p.Brand)
                .HasMaxLength(100);


            // Navigation Properties 
            builder.HasOne(p => p.Seller)
                .WithMany()
                .HasForeignKey("SellerId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey("CategoryId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.ProductItems)
                .WithOne(pi => pi.Product)
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Reviews)
                .WithOne(rv => rv.Product)
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Cascade);


            builder.Metadata.FindNavigation(nameof(Product.ProductItems))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.Metadata.FindNavigation(nameof(Product.Reviews))!
             .SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(p => p.Name);
            builder.HasIndex("CategoryId");
            builder.HasIndex("SellerId");
        }
    }
}
