namespace KitTaoBao.Application.DTOs.Payments;

public class SubmitTransferDto
{
    public Guid OrderId { get; set; }
    public string? ScreenshotFileName { get; set; }
}
