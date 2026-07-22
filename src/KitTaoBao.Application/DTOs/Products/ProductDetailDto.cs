using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Application.DTOs.Products;

public class ProductDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ChineseName { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal Weight { get; set; }
    public string? TaobaoUrl { get; set; }
    public string? EstimatedShippingTime { get; set; }
    public bool IsFeatured { get; set; }
    public ProductStatus Status { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public List<ProductImageDto> Images { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
