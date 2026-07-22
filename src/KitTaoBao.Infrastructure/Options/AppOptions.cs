namespace KitTaoBao.Infrastructure.Options;

public class AppSettings
{
    public const string SectionName = "App";
    public string BaseUrl { get; set; } = string.Empty;
    public bool ForceHttps { get; set; } = true;
}

public class AnalyticsSettings
{
    public const string SectionName = "Analytics";
    public string? GoogleAnalyticsId { get; set; }
    public string? FacebookPixelId { get; set; }
}
