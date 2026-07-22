namespace KitTaoBao.Application.DTOs.Orders;

public class OrderItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductChineseName { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Weight { get; set; }
    public string? ProductImageUrl { get; set; }
    public string? TaobaoUrl { get; set; }
    public decimal LineTotal { get; set; }
}
