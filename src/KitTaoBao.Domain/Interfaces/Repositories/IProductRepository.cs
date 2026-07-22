using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Domain.Interfaces.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetFeaturedAsync(int count, CancellationToken cancellationToken = default);
    Task<PagedResult<Product>> SearchPagedAsync(
        string? searchTerm,
        Guid? categoryId,
        ProductStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
