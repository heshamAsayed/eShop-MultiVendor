using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Products;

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

            builder.Property(r => r.IsReply)
                .HasDefaultValue(false);


            // Navigation Properties
            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey("ProductId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // Self - referencing
            builder.HasOne(r => r.ParentReview)
                .WithMany(r => r.Replies)
                .HasForeignKey("ParentReviewId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.Metadata.FindNavigation(nameof(Review.Replies))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);


            // Indexing
            builder.HasIndex("ProductId");
            builder.HasIndex("UserId");
            builder.HasIndex("ParentReviewId");
        }
    }
}
