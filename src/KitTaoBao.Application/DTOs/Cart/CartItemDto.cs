namespace KitTaoBao.Application.DTOs.Cart;

public class CartItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductChineseName { get; set; }
    public string ProductSlug { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public decimal Weight { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => Price * Quantity;
}
