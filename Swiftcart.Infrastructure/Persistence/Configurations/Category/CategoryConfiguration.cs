using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SwiftCart.Infrastructure.Persistence.Configurations.Category
{
    public class CategoryConfiguration : IEntityTypeConfiguration<SwiftCart.Core.Entities.Categories.Category>
    {
        public void Configure(EntityTypeBuilder<SwiftCart.Core.Entities.Categories.Category> builder)
        {
            // Primary Key
            builder.HasKey(c => c.Id);

            // Properties
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(c => c.Description)
                .IsRequired(false)
                .HasMaxLength(256);

            builder.Property(c => c.ImageUrl)
                .HasMaxLength(500)
                .IsRequired(false);


            // Indexs
            builder.HasIndex(c => c.Name)
                .IsUnique();
        }
    }
}
