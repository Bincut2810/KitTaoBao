using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.Features.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.Categories;

public class IndexModel : PageModel
{
    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    public List<CategoryListDto> Categories { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCategoriesQuery(ActiveOnly: true), cancellationToken);
        if (result.IsSuccess && result.Value is not null)
        {
            Categories = result.Value;
        }
    }
}
