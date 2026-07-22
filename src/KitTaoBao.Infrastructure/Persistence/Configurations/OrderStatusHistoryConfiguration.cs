using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("OrderStatusHistories");
        builder.ConfigureBaseEntity();

        builder.Property(h => h.Note).HasMaxLength(2000);
        builder.Property(h => h.ChangedBy).IsRequired().HasMaxLength(200);
        builder.Property(h => h.ChangedAt).IsRequired();

        builder.HasIndex(h => h.OrderId);
    }
}
