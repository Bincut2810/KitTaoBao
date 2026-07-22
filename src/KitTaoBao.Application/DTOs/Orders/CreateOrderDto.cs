namespace KitTaoBao.Application.DTOs.Orders;

public class CreateOrderDto
{
    public CheckoutCustomerDto Customer { get; set; } = new();
    public List<CreateOrderItemDto> Items { get; set; } = new();
    public string? Note { get; set; }
}
