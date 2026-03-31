using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Orders;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Orders
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(oi => oi.Id);
            builder.Property(oi => oi.Quantity)
                .HasDefaultValue(1);
            builder.Property(oi => oi.PriceAtPurchase)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            builder.Ignore(oi => oi.TotalPrice);

            // Navigate Properties
            builder.HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey("OrderId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(oi => oi.Product)
                .WithMany()
                .IsRequired()
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex("OrderId");
            builder.HasIndex("ProductId");
        }
    }
}
