using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid? AdminUserId { get; set; }
    public string AdminEmail { get; set; } = string.Empty;
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    public AdminUser? AdminUser { get; set; }
}
