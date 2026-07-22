using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Application.DTOs.Orders;

public class OrderStatusHistoryDto
{
    public Guid Id { get; set; }
    public OrderStatus? FromStatus { get; set; }
    public OrderStatus ToStatus { get; set; }
    public string? Note { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}
