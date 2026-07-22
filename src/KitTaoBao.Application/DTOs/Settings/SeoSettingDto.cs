namespace KitTaoBao.Application.DTOs.Settings;

public class SeoSettingDto
{
    public Guid Id { get; set; }
    public string PageKey { get; set; } = string.Empty;
    public string MetaTitle { get; set; } = string.Empty;
    public string? MetaDescription { get; set; }
    public string? CanonicalUrl { get; set; }
    public string? OgImage { get; set; }
    public string? Keywords { get; set; }
}
