namespace KitTaoBao.Application.DTOs.Banner;

public class UpdateBannerDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? LinkUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public Stream? NewImageStream { get; set; }
    public string? NewImageFileName { get; set; }
}
