namespace KitTaoBao.Infrastructure.Options;

public class VietQrSettings
{
    public const string SectionName = "VietQr";

    /// <summary>
    /// Bank BIN code used by VietQR. Techcombank BIN is 970407.
    /// </summary>
    public string BankId { get; set; } = "970407";

    public string AccountNo { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;

    /// <summary>
    /// VietQR image template, e.g. "compact2".
    /// </summary>
    public string Template { get; set; } = "compact2";
}
