using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        AuditAction action,
        string entityType,
        Guid? entityId,
        string? oldValues = null,
        string? newValues = null,
        CancellationToken cancellationToken = default);
}
