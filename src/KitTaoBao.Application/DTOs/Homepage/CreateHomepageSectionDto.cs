namespace KitTaoBao.Application.DTOs.Homepage;

public class CreateHomepageSectionDto
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsVisible { get; set; } = true;
}
