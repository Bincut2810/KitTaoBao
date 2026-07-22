using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Application.Features.Homepage.Commands;
using KitTaoBao.Application.Features.Homepage.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Homepage;

public class IndexModel : PageModel
{
    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    public List<HomepageSectionDto> Sections { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Nội dung trang chủ";
        var result = await _sender.Send(new GetHomepageSectionsQuery(), cancellationToken);
        Sections = result.Value ?? new();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteHomepageSectionCommand(id), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã xóa mục nội dung." : result.Error;
        return RedirectToPage();
    }
}
