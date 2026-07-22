using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Application.DTOs.Products;

public class UpdateProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ChineseName { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal Weight { get; set; }
    public string? TaobaoUrl { get; set; }
    public string? EstimatedShippingTime { get; set; }
    public bool IsFeatured { get; set; }
    public ProductStatus Status { get; set; }
    public Guid CategoryId { get; set; }
    public List<Guid> ImageIdsToRemove { get; set; } = new();
    public List<ImageUploadDto> NewImages { get; set; } = new();
}
