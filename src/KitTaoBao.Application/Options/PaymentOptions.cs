namespace KitTaoBao.Application.Options;

/// <summary>
/// VietQR / bank payment settings. Bound from the "Payment" configuration section
/// (env: Payment__BankCode, Payment__BankName, Payment__AccountNumber, Payment__AccountName, Payment__Currency).
/// </summary>
public class PaymentOptions
{
    public const string SectionName = "Payment";

    /// <summary>VietQR bank BIN / NAPAS code (e.g. Techcombank 970407).</summary>
    public string BankCode { get; set; } = string.Empty;

    public string BankName { get; set; } = string.Empty;

    public string AccountNumber { get; set; } = string.Empty;

    public string AccountName { get; set; } = string.Empty;

    public string Currency { get; set; } = string.Empty;

    /// <summary>VietQR image template (e.g. compact2). Optional; defaults applied in the QR service when empty.</summary>
    public string Template { get; set; } = string.Empty;
}
