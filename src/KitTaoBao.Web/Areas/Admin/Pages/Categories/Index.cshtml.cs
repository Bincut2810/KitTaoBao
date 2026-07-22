using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.Features.Categories.Commands;
using KitTaoBao.Application.Features.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Categories;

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
        ViewData["Title"] = "Danh mục";
        var result = await _sender.Send(new GetCategoriesQuery(false), cancellationToken);
        Categories = (result.Value ?? new()).OrderBy(c => c.SortOrder).ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteCategoryCommand(id), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã xóa danh mục." : result.Error;
        return RedirectToPage();
    }
}
