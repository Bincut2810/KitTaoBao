using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Application.Features.Products.Queries;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.Products;

public class DetailsModel : PageModel
{
    private readonly ISender _sender;

    public DetailsModel(ISender sender)
    {
        _sender = sender;
    }

    public ProductDetailDto? Product { get; private set; }

    public List<ProductListDto> RelatedProducts { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(string slug, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProductBySlugQuery(slug), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return NotFound();
        }

        Product = result.Value;
        ViewData["Title"] = Product.Name;
        ViewData["MetaDescription"] = Product.Description?.Length > 160
            ? Product.Description[..160]
            : Product.Description ?? Product.Name;

        var relatedResult = await _sender.Send(
            new GetProductsQuery(new PagedRequest { PageNumber = 1, PageSize = 5 }, null, Product.CategoryId, ProductStatus.Active),
            cancellationToken);

        RelatedProducts = (relatedResult.Value?.Items ?? new List<ProductListDto>())
            .Where(p => p.Id != Product.Id)
            .Take(4)
            .ToList();

        return Page();
    }
}
