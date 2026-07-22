using KitTaoBao.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitTaoBao.Infrastructure.Persistence.Configurations.Common;

internal static class BaseEntityConfigurationExtensions
{
    /// <summary>
    /// Applies the shared BaseEntity column/index configuration common to every entity
    /// (Id, audit stamps, soft-delete flag).
    /// </summary>
    public static void ConfigureBaseEntity<T>(this EntityTypeBuilder<T> builder) where T : BaseEntity
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired();
        builder.Property(e => e.CreatedBy).HasMaxLength(200);
        builder.Property(e => e.UpdatedBy).HasMaxLength(200);

        builder.Property(e => e.IsDeleted).IsRequired().HasDefaultValue(false);

        builder.HasIndex(e => e.IsDeleted);
    }

    /// <summary>
    /// Postgres partial-index predicate that excludes soft-deleted rows, so "unique" business
    /// keys (slug, order number, email, ...) can be reused once the original row is soft-deleted.
    /// </summary>
    public const string NotDeletedFilter = "\"IsDeleted\" = FALSE";
}
