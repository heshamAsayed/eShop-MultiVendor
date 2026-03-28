using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Products;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Products
{
    public class ProductItemConfiguration : IEntityTypeConfiguration<ProductItem>
    {
        public void Configure(EntityTypeBuilder<ProductItem> builder)
        {
            // Primary Key
            builder.HasKey(pi => pi.Id);

            // Properties
            builder.Property(pi => pi.Color)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(pi => pi.Size)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(pi => pi.VideoUrl)
                .HasMaxLength(500);

            // For Images list, EF Core لا يدعم List<string> بشكل مباشر
            // ممكن تستخدم JSON conversion
            builder.Property(pi => pi.Images)
                .HasConversion(
                    v => string.Join(';', v ?? new List<string>()),
                    v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
                ).Metadata.SetValueComparer(
                new ValueComparer<List<string>>(
                    (c1, c2) => c1.SequenceEqual(c2),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToList()
                    ));

            // Relationships
            builder.HasOne(pi => pi.product)
                .WithOne(p => p.ProductItem)
                .HasForeignKey<ProductItem>(pi => pi.Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Specifications
            builder.OwnsOne(p => p.Specifications, spec =>
            {
                spec.Property(s => s.CPU).HasMaxLength(100);
                spec.Property(s => s.RAM).HasMaxLength(50);
                spec.Property(s => s.Storage).HasMaxLength(100);
                spec.Property(s => s.Display).HasMaxLength(50);
                spec.Property(s => s.Battery).HasMaxLength(50);
                spec.Property(s => s.OperatingSystem).HasMaxLength(50);
            });
        }
    }
}