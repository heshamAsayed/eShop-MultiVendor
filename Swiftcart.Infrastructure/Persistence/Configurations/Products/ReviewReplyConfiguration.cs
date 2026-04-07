using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Products.Comments;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Products
{
    public class ReviewReplyConfiguration : IEntityTypeConfiguration<ReviewReply>
    {
        public void Configure(EntityTypeBuilder<ReviewReply> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Comment)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired(false);

            builder.HasOne(x => x.Review)
                .WithMany(r => r.Replies)
                .HasForeignKey("ReviewId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Replies)
                .WithOne()
                .HasForeignKey("ParentReplyId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex("ReviewId");
            builder.HasIndex("UserId");
        }
    }
}
