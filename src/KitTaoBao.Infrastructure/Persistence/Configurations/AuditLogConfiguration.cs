using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.ConfigureBaseEntity();

        builder.Property(l => l.AdminEmail).IsRequired().HasMaxLength(200);
        builder.Property(l => l.EntityType).IsRequired().HasMaxLength(200);
        builder.Property(l => l.OldValues).HasColumnType("text");
        builder.Property(l => l.NewValues).HasColumnType("text");
        builder.Property(l => l.IpAddress).HasMaxLength(64);
        builder.Property(l => l.UserAgent).HasMaxLength(500);

        builder.HasIndex(l => l.AdminUserId);
        builder.HasIndex(l => new { l.EntityType, l.EntityId });
        builder.HasIndex(l => l.Action);
        builder.HasIndex(l => l.CreatedAt);
    }
}
