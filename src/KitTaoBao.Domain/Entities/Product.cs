using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ChineseName { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal Weight { get; set; }
    public string? TaobaoUrl { get; set; }
    public string? EstimatedShippingTime { get; set; }
    public bool IsFeatured { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Draft;
    public Guid CategoryId { get; set; }

    public Category Category { get; set; } = null!;
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}
