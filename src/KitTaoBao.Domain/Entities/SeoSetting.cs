using KitTaoBao.Domain.Common;

namespace KitTaoBao.Domain.Entities;

public class SeoSetting : BaseEntity
{
    public string PageKey { get; set; } = string.Empty;
    public string MetaTitle { get; set; } = string.Empty;
    public string? MetaDescription { get; set; }
    public string? CanonicalUrl { get; set; }
    public string? OgImage { get; set; }
    public string? Keywords { get; set; }
}
