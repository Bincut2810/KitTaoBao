using KitTaoBao.Domain.Entities;
using KitTaoBao.Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations;

public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
{
    public void Configure(EntityTypeBuilder<AdminUser> builder)
    {
        builder.ToTable("AdminUsers");
        builder.ConfigureBaseEntity();

        builder.Property(a => a.Email).IsRequired().HasMaxLength(200);
        builder.Property(a => a.PasswordHash).IsRequired().HasMaxLength(500);
        builder.Property(a => a.FullName).IsRequired().HasMaxLength(200);

        builder.HasIndex(a => a.Email)
            .IsUnique()
            .HasFilter(BaseEntityConfigurationExtensions.NotDeletedFilter);

        builder.HasIndex(a => a.IsActive);

        builder.HasMany(a => a.AuditLogs)
            .WithOne(l => l.AdminUser)
            .HasForeignKey(l => l.AdminUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
