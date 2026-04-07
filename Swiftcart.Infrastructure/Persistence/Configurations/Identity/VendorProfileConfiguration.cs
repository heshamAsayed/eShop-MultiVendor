using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Identity
{
    public class VendorProfileConfiguration : IEntityTypeConfiguration<VendorProfile>
    {
        public void Configure(EntityTypeBuilder<VendorProfile> builder)
        {
            builder.HasKey("UserId");

            builder.Property(v => v.StoreName)
                 .IsRequired()
                 .HasMaxLength(100);

            builder.Property(vp => vp.JoinedAt)
                .IsRequired();

            builder.Property(vp => vp.IsApproved)
                .HasDefaultValue(false);

            // Navigation Properties 
            builder.HasOne(v => v.User)
                .WithOne(u => u.VendorProfile)
                .HasForeignKey<VendorProfile>("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex("UserId")
                .IsUnique();
            builder.HasIndex(v => v.StoreName)
                .IsUnique();
        }
    }
}
