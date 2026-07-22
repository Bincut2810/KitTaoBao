namespace KitTaoBao.Infrastructure.Options;

public class BankSettings
{
    public const string SectionName = "Bank";

    public string BankName { get; set; } = "Techcombank";
    public string BankShortName { get; set; } = "TCB";
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
}
