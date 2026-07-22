using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class HomepageBannerConfiguration : IEntityTypeConfiguration<HomepageBanner>
{
    public void Configure(EntityTypeBuilder<HomepageBanner> builder)
    {
        builder.ToTable("HomepageBanners");
        builder.ConfigureBaseEntity();

        builder.Property(b => b.Title).IsRequired().HasMaxLength(300);
        builder.Property(b => b.Subtitle).HasMaxLength(500);
        builder.Property(b => b.ImageUrl).IsRequired().HasMaxLength(1000);
        builder.Property(b => b.PublicId).HasMaxLength(300);
        builder.Property(b => b.LinkUrl).HasMaxLength(1000);

        builder.HasIndex(b => b.IsActive);
        builder.HasIndex(b => b.SortOrder);
    }
}
