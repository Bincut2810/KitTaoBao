using KitTaoBao.Domain.Common;

namespace KitTaoBao.Domain.Entities;

public class AdminUser : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
