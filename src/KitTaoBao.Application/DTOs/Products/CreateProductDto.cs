using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Application.DTOs.Products;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string? ChineseName { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal Weight { get; set; }
    public string? TaobaoUrl { get; set; }
    public string? EstimatedShippingTime { get; set; }
    public bool IsFeatured { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Draft;
    public Guid CategoryId { get; set; }
    public List<ImageUploadDto> Images { get; set; } = new();
}
