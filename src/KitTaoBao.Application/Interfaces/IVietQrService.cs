namespace KitTaoBao.Application.Interfaces;

public interface IVietQrService
{
    /// <summary>
    /// Builds a VietQR image URL from <see cref="Options.PaymentOptions"/>.
    /// Optional overrides replace configured values when non-empty.
    /// </summary>
    string GenerateQrUrl(
        decimal amount,
        string transferContent,
        string? bankCode = null,
        string? accountNo = null,
        string? accountName = null);
}
