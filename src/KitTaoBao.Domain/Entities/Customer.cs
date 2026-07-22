using KitTaoBao.Domain.Common;

namespace KitTaoBao.Domain.Entities;

public class Customer : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Province { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string Ward { get; set; } = string.Empty;
    public string DetailedAddress { get; set; } = string.Empty;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
