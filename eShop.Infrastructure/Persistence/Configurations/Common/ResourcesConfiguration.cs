using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using eShop.Core.Entities.Common;

namespace eShop.Infrastructure.Persistence.Configurations.Common
{
    public class ResourcesConfiguration : IEntityTypeConfiguration<Resources>
    {
        public void Configure(EntityTypeBuilder<Resources> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(rs => rs.ResourceURL)
                .IsRequired();
            builder.Property(rs => rs.IsImage)
                .IsRequired();
        }
    }
}
