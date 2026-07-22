using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Application.Features.Categories.Queries;
using KitTaoBao.Application.Features.Homepage.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    public HomepageDataDto Homepage { get; private set; } = new();

    public List<CategoryListDto> Categories { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var homepageResult = await _sender.Send(new GetHomepageDataQuery(), cancellationToken);
        if (homepageResult.IsSuccess && homepageResult.Value is not null)
        {
            Homepage = homepageResult.Value;
        }

        var categoriesResult = await _sender.Send(new GetCategoriesQuery(ActiveOnly: true), cancellationToken);
        if (categoriesResult.IsSuccess && categoriesResult.Value is not null)
        {
            Categories = categoriesResult.Value;
        }
    }
}
