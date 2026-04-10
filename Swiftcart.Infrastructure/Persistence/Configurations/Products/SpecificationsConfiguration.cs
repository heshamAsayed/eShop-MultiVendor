using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Products
{
    public class SpecificationsConfiguration : IEntityTypeConfiguration<Specifications>
    {
        public void Configure(EntityTypeBuilder<Specifications> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.ProductItemId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(s => s.SpecKey)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.SpecValue)
                .IsRequired()
                .HasMaxLength(500);

            // Navigation Property - Explicit FK
            builder.HasOne(s => s.ProductItem)
                .WithMany()
                .HasForeignKey(s => s.ProductItemId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(s => s.ProductItemId);
        }
    }
}
