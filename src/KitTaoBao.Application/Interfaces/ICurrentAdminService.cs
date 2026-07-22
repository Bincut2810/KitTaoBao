namespace KitTaoBao.Application.Interfaces;

public interface ICurrentAdminService
{
    bool IsAuthenticated { get; }
    Guid? UserId { get; }
    string? Email { get; }
    string? FullName { get; }
    string? IpAddress { get; }
    string? UserAgent { get; }
}
