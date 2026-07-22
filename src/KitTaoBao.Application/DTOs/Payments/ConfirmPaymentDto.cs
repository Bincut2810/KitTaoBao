namespace KitTaoBao.Application.DTOs.Payments;

public class ConfirmPaymentDto
{
    public Guid OrderId { get; set; }
    public string? Note { get; set; }
}
