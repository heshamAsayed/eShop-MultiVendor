using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Products.Comments;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Products
{
    public class ReviewsConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Rating)
                .IsRequired();

            builder.Property(r => r.Comment)
                .HasMaxLength(2000);

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey("ProductId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.Replies)
                .WithOne(rr => rr.Review)
                .HasForeignKey("ReviewId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex("ProductId");
            builder.HasIndex("UserId");
        }
    }
}
