using KitTaoBao.Domain.Entities;

namespace KitTaoBao.Domain.Interfaces.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoryWithProductCount>> GetActiveWithProductCountAsync(
        CancellationToken cancellationToken = default);
}

public record CategoryWithProductCount(
    Category Category,
    int ProductCount);
