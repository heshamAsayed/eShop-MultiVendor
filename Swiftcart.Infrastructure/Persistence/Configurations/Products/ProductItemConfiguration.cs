using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Products;
using System.Text.Json;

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

            // Handling List<string> Images (Conversion to JSON)
            // For Images list
            builder.Property(pi => pi.Images)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!) ?? new List<string>()
                )
                .Metadata.SetValueComparer(new ValueComparer<IReadOnlyCollection<string>>(
                    (c1, c2) => c1!.SequenceEqual(c2!),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToList()
                ));

            // Navigation Properties 
            builder.HasOne(pi => pi.Product)
                .WithMany(p => p.ProductItems)
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Cascade);

            //builder.HasOne(pi => pi.Specifications)
            //    .WithOne()
            //    .HasForeignKey<ProductItem>("SpecificationsId")
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder.Metadata.FindNavigation(nameof(ProductItem.Images))!
            //.SetPropertyAccessMode(PropertyAccessMode.Field);

            // Specifications
            builder.OwnsOne(p => p.Specifications, spec =>
            {
                spec.Property(s => s.Id).HasMaxLength(50).IsRequired();
                spec.Property(s => s.CPU).HasMaxLength(100);
                spec.Property(s => s.RAM).HasMaxLength(50);
                spec.Property(s => s.Storage).HasMaxLength(100);
                spec.Property(s => s.Display).HasMaxLength(50);
                spec.Property(s => s.Battery).HasMaxLength(50);
                spec.Property(s => s.OperatingSystem).HasMaxLength(50);
            });


            builder.HasIndex("ProductId");
        }
    }
}