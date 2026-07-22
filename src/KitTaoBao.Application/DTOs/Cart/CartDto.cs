namespace KitTaoBao.Application.DTOs.Cart;

public class CartDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public int ItemCount => Items.Sum(i => i.Quantity);
    public decimal SubTotal => Items.Sum(i => i.LineTotal);
    public decimal TotalWeight => Items.Sum(i => i.Weight * i.Quantity);
}
