using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");
        builder.ConfigureBaseEntity();

        builder.Property(i => i.ProductName).IsRequired().HasMaxLength(300);
        builder.Property(i => i.ProductChineseName).HasMaxLength(300);
        builder.Property(i => i.UnitPrice).HasColumnType("decimal(18,2)");
        builder.Property(i => i.Weight).HasColumnType("decimal(10,3)");
        builder.Property(i => i.ProductImageUrl).HasMaxLength(1000);
        builder.Property(i => i.TaobaoUrl).HasMaxLength(1000);

        builder.HasIndex(i => i.OrderId);
        builder.HasIndex(i => i.ProductId);

        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(i => i.LineTotal);
    }
}
