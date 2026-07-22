using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class HomepageSectionConfiguration : IEntityTypeConfiguration<HomepageSection>
{
    public void Configure(EntityTypeBuilder<HomepageSection> builder)
    {
        builder.ToTable("HomepageSections");
        builder.ConfigureBaseEntity();

        builder.Property(s => s.Key).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Title).IsRequired().HasMaxLength(300);
        builder.Property(s => s.Content).HasMaxLength(4000);
        builder.Property(s => s.ImageUrl).HasMaxLength(1000);

        builder.HasIndex(s => s.Key)
            .IsUnique()
            .HasFilter(BaseEntityConfigurationExtensions.NotDeletedFilter);

        builder.HasIndex(s => s.IsActive);
        builder.HasIndex(s => s.SortOrder);
    }
}
