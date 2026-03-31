using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Orders;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Orders
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.CreatedAt)
                .IsRequired();
            builder.Property(o => o.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(o => o.IsPaid)
                .HasDefaultValue(false);
            builder.Ignore(o => o.TotalAmount);

            // Navigate Properties
            builder.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.Items)
                .WithOne(oi => oi.Order)
                .HasForeignKey("OrderId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.Metadata.FindNavigation(nameof(Order.Items))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);

            // Indexes
            builder.HasIndex("UserId");
            builder.HasIndex(o => o.CreatedAt);
        }
    }
}
