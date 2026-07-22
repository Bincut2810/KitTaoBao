namespace KitTaoBao.Application.DTOs.Common;

public class ImageUploadDto
{
    public Stream Stream { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
}
