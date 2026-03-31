using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.SubscribeOffers;

namespace SwiftCart.Infrastructure.Persistence.Configurations.SubscribeOffers
{
    public class OfferConfiguration : IEntityTypeConfiguration<Offer>
    {
        public void Configure(EntityTypeBuilder<Offer> builder)
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Title)
                .HasMaxLength(200)
                .IsRequired(false);
            builder.Property(o => o.Description)
                .HasMaxLength(1000);
            builder.Property(o => o.DiscountPercentage)
                .HasColumnType("decimal(5, 2)")
                .IsRequired();
            builder.Property(o => o.CreatedAt)
                .IsRequired();
            builder.Ignore(o => o.IsActive);


            // Navigation property 
            builder.HasOne(o => o.Product)
                .WithMany()
                .HasForeignKey("ProductId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex("ProductId");
            builder.HasIndex(o => o.ValidUntil);

        }
    }
}
