using KitTaoBao.Domain.Common;

namespace KitTaoBao.Domain.Entities;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? PublicId { get; set; }
    public int SortOrder { get; set; }
    public bool IsPrimary { get; set; }
    public string? Alt { get; set; }

    public Product Product { get; set; } = null!;
}
