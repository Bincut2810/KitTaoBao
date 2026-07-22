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

namespace KitTaoBao.Web.Pages.Categories;

public class DetailsModel : PageModel
{
    private readonly ISender _sender;

    public DetailsModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageNumber { get; set; } = 1;

    public CategoryDto? Category { get; private set; }

    public PagedResult<ProductListDto> Products { get; private set; } = PagedResult<ProductListDto>.Empty(1, 12);

    public string Slug { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(string slug, CancellationToken cancellationToken)
    {
        var categoryResult = await _sender.Send(new GetCategoryBySlugQuery(slug), cancellationToken);
        if (categoryResult.IsFailure || categoryResult.Value is null)
        {
            return NotFound();
        }

        Category = categoryResult.Value;
        Slug = slug;
        ViewData["Title"] = Category.Name;
        ViewData["MetaDescription"] = Category.Description ?? $"Sản phẩm order Taobao thuộc danh mục {Category.Name}.";

        var pageNumber = PageNumber < 1 ? 1 : PageNumber;
        var paging = new PagedRequest { PageNumber = pageNumber, PageSize = 12 };
        var productsResult = await _sender.Send(
            new GetProductsQuery(paging, null, Category.Id, ProductStatus.Active),
            cancellationToken);
        Products = productsResult.Value ?? PagedResult<ProductListDto>.Empty(pageNumber, 12);

        return Page();
    }
}
