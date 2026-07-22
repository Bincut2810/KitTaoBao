using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Application.Features.Categories.Queries;
using KitTaoBao.Application.Features.Products.Commands;
using KitTaoBao.Application.Features.Products.Queries;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Products;

public class IndexModel : PageModel
{
    private const int PageSize = 15;

    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? CategoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public ProductStatus? Status { get; set; }

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageNumber { get; set; } = 1;

    public PagedResult<ProductListDto> Products { get; private set; } = PagedResult<ProductListDto>.Empty(1, PageSize);

    public List<CategoryListDto> Categories { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Sản phẩm";

        var categoriesResult = await _sender.Send(new GetCategoriesQuery(false), cancellationToken);
        Categories = categoriesResult.Value ?? new();

        var pageNumber = PageNumber < 1 ? 1 : PageNumber;
        var paging = new PagedRequest { PageNumber = pageNumber, PageSize = PageSize };
        var result = await _sender.Send(new GetProductsQuery(paging, Search, CategoryId, Status), cancellationToken);
        Products = result.Value ?? PagedResult<ProductListDto>.Empty(pageNumber, PageSize);
    }

    public async Task<IActionResult> OnPostToggleFeaturedAsync(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new ToggleFeaturedCommand(id), cancellationToken);
        return RedirectToPage(new { Search, CategoryId, Status, p = PageNumber });
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteProductCommand(id), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã xóa sản phẩm." : result.Error;
        return RedirectToPage(new { Search, CategoryId, Status, p = PageNumber });
    }
}
