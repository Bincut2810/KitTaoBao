using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Application.Features.Categories.Queries;
using KitTaoBao.Application.Features.Products.Queries;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.Products;

public class IndexModel : PageModel
{
    private const int PageSize = 12;

    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? CategoryId { get; set; }

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageNumber { get; set; } = 1;

    public PagedResult<ProductListDto> Products { get; private set; } = PagedResult<ProductListDto>.Empty(1, PageSize);

    public List<CategoryListDto> Categories { get; private set; } = new();

    public string? CategoryName { get; private set; }

    public string BaseQuery =>
        $"search={Uri.EscapeDataString(Search ?? string.Empty)}&categoryId={CategoryId}";

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var categoriesResult = await _sender.Send(new GetCategoriesQuery(ActiveOnly: true), cancellationToken);
        if (categoriesResult.IsSuccess && categoriesResult.Value is not null)
        {
            Categories = categoriesResult.Value;
            CategoryName = Categories.FirstOrDefault(c => c.Id == CategoryId)?.Name;
        }

        var pageNumber = PageNumber < 1 ? 1 : PageNumber;
        var paging = new PagedRequest { PageNumber = pageNumber, PageSize = PageSize };

        var result = await _sender.Send(
            new GetProductsQuery(paging, Search, CategoryId, ProductStatus.Active),
            cancellationToken);

        if (result.IsSuccess && result.Value is not null)
        {
            Products = result.Value;
        }
    }
}
