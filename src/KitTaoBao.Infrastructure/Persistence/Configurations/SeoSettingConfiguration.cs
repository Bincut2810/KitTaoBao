using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class SeoSettingConfiguration : IEntityTypeConfiguration<SeoSetting>
{
    public void Configure(EntityTypeBuilder<SeoSetting> builder)
    {
        builder.ToTable("SeoSettings");
        builder.ConfigureBaseEntity();

        builder.Property(s => s.PageKey).IsRequired().HasMaxLength(100);
        builder.Property(s => s.MetaTitle).IsRequired().HasMaxLength(300);
        builder.Property(s => s.MetaDescription).HasMaxLength(500);
        builder.Property(s => s.CanonicalUrl).HasMaxLength(1000);
        builder.Property(s => s.OgImage).HasMaxLength(1000);
        builder.Property(s => s.Keywords).HasMaxLength(500);

        builder.HasIndex(s => s.PageKey)
            .IsUnique()
            .HasFilter(BaseEntityConfigurationExtensions.NotDeletedFilter);
    }
}
