namespace KitTaoBao.Web.Common;

/// <summary>
/// Lightweight view model shared by every paged list page (customer + admin)
/// to render a consistent pagination control. <see cref="BaseQuery"/> should
/// contain the current query string without the "p" (page number) parameter and without
/// a leading "?" or "&amp;" separator (e.g. "search=abc&amp;categoryId=1").
/// </summary>
public class PaginationViewModel
{
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public string Path { get; set; } = string.Empty;
    public string BaseQuery { get; set; } = string.Empty;

    public string UrlFor(int page)
    {
        // Use "p" — Razor Pages reserves the "page" route value for the page path.
        var query = string.IsNullOrWhiteSpace(BaseQuery) ? $"p={page}" : $"{BaseQuery}&p={page}";
        return $"{Path}?{query}";
    }
}
