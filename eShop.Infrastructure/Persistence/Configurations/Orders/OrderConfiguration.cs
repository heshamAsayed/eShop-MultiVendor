using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using eShop.Core.Entities.Orders;

namespace eShop.Infrastructure.Persistence.Configurations.Orders
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(o => o.CreatedAt)
                .IsRequired();

            builder.Property(o => o.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(o => o.ShippingAddress)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(o => o.PaymentMethodName)
                .HasMaxLength(100);

            builder.Property(o => o.PaymentInvoiceNumber)
                .HasMaxLength(100);

            builder.Property(o => o.PaymentInvoiceId)
                .HasMaxLength(100);

            builder.Property(o => o.PaymentInvoiceKey)
                .HasMaxLength(200);

            builder.Property(o => o.PaymentReferenceCode)
                .HasMaxLength(200);

            builder.Property(o => o.PaymentReferenceQrCode)
                .HasColumnType("nvarchar(max)");

            builder.Property(o => o.PaymentReferenceExpiresAt);

            builder.Property(o => o.OrderNumber)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(o => o.IsPaid)
                .HasDefaultValue(false);

            builder.Ignore(o => o.TotalAmount);

            // Navigate Properties
            builder.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(o => o.orderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(o => o.UserId);
            builder.HasIndex(o => o.CreatedAt);
        }
    }
}
