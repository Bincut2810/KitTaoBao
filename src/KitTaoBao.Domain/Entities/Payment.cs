using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public string TransferContent { get; set; } = string.Empty;
    public string? ScreenshotUrl { get; set; }
    public string? ScreenshotPublicId { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime? ConfirmedAt { get; set; }
    public string? ConfirmedBy { get; set; }
    public string? VietQrUrl { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? Note { get; set; }

    public Order Order { get; set; } = null!;
}
