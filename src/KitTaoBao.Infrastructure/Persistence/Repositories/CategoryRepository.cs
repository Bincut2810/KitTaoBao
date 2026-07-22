using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KitTaoBao.Infrastructure.Persistence.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        await DbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<CategoryWithProductCount>> GetActiveWithProductCountAsync(
        CancellationToken cancellationToken = default)
    {
        var results = await DbSet
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .Select(c => new
            {
                Category = c,
                ProductCount = c.Products.Count(p => p.Status == ProductStatus.Active)
            })
            .ToListAsync(cancellationToken);

        return results
            .Select(r => new CategoryWithProductCount(r.Category, r.ProductCount))
            .ToList();
    }
}
