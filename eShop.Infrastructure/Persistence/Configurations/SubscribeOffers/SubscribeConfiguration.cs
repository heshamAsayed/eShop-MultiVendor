using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using eShop.Core.Entities.SubscribeOffers;

namespace eShop.Infrastructure.Persistence.Configurations.SubscribeOffers
{
    public class SubscribeConfiguration : IEntityTypeConfiguration<Subscribe>
    {
        public void Configure(EntityTypeBuilder<Subscribe> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Email)
                .HasMaxLength(255)
                .IsRequired();
            builder.Property(s => s.SubscribedAt)
                .IsRequired();
            builder.Property(s => s.IsSubscribe)
                .HasDefaultValue(true)
                .IsRequired();

            // Navigation properties
            builder.HasOne(s => s.Category)
                .WithMany()
                .HasForeignKey("CategoryId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(s => s.User)
                .WithMany()
                .HasForeignKey("UserId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes
            builder.HasIndex("Email", "CategoryId").IsUnique();
        }

    }
    }
