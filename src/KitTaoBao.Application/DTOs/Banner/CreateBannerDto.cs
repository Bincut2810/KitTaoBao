namespace KitTaoBao.Application.DTOs.Banner;

public class CreateBannerDto
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? LinkUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public Stream ImageStream { get; set; } = null!;
    public string ImageFileName { get; set; } = string.Empty;
}
