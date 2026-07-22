using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages");
        builder.ConfigureBaseEntity();

        builder.Property(i => i.Url).IsRequired().HasMaxLength(1000);
        builder.Property(i => i.PublicId).HasMaxLength(300);
        builder.Property(i => i.Alt).HasMaxLength(300);

        builder.HasIndex(i => i.ProductId);
        builder.HasIndex(i => i.IsPrimary);
    }
}
