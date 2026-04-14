using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using eShop.Core.Entities.Orders;

namespace eShop.Infrastructure.Persistence.Configurations.Orders
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(oi => oi.Id);

            builder.Property(oi => oi.OrderId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(oi => oi.ProductId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(oi => oi.Quantity)
                .HasDefaultValue(1);

            builder.Property(oi => oi.PriceItem)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Ignore(oi => oi.TotalPrice);

            // Navigate Properties
            builder.HasOne(oi => oi.Order)
                .WithMany(o => o.orderItems)
                .HasForeignKey(oi => oi.OrderId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(oi => oi.Product)
                .WithMany(p => p.Items)
                .HasForeignKey(oi => oi.ProductId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(oi => oi.OrderId);
            builder.HasIndex(oi => oi.ProductId);
        }
    }
}
