namespace KitTaoBao.Application.Interfaces;

public interface ISlugService
{
    string GenerateSlug(string input);

    Task<string> EnsureUniqueProductSlugAsync(
        string baseSlug,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<string> EnsureUniqueCategorySlugAsync(
        string baseSlug,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);
}
