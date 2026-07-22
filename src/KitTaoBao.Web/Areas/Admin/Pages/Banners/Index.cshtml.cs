using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Application.Features.Banners.Commands;
using KitTaoBao.Application.Features.Banners.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Banners;

public class IndexModel : PageModel
{
    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    public List<BannerDto> Banners { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Banner trang chủ";
        var result = await _sender.Send(new GetBannersQuery(false), cancellationToken);
        Banners = result.Value ?? new();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteBannerCommand(id), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã xóa banner." : result.Error;
        return RedirectToPage();
    }
}
