namespace KitTaoBao.Application.DTOs.Settings;

public class CompanyInfoDto
{
    public string SiteName { get; set; } = string.Empty;
    public string? SiteDescription { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string BankAccountName { get; set; } = string.Empty;
}
