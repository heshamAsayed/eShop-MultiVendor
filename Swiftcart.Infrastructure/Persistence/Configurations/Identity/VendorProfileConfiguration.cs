using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Identity
{
    public class VendorProfileConfiguration : IEntityTypeConfiguration<VendorProfile>
    {
        public void Configure(EntityTypeBuilder<VendorProfile> builder)
        {
            // Table PK column is "UserId" (shared with FK to User). CLR property is IdsEntity.Id.
            builder.Property(v => v.Id)
                .HasColumnName("UserId");

            builder.HasKey(v => v.Id);

            builder.Property(v => v.StoreName)
                 .IsRequired()
                 .HasMaxLength(100);

            builder.Property(vp => vp.JoinedAt)
                .IsRequired();

            builder.Property(vp => vp.IsApproved)
                .HasDefaultValue(false);

            builder.Property(vp => vp.IsRejected)
                .HasDefaultValue(false);

            builder.HasOne(v => v.User)
                .WithOne(u => u.VendorProfile)
                .HasForeignKey<VendorProfile>(v => v.Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(v => v.Id)
                .IsUnique();
            builder.HasIndex(v => v.StoreName)
                .IsUnique();
        }
    }
}
