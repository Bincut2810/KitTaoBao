using KitTaoBao.Application.DTOs.Faq;
using KitTaoBao.Application.Features.Faqs.Commands;
using KitTaoBao.Application.Features.Faqs.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Faqs;

public class IndexModel : PageModel
{
    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    public List<FaqDto> Faqs { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Câu hỏi thường gặp";
        var result = await _sender.Send(new GetFaqsQuery(false), cancellationToken);
        Faqs = result.Value ?? new();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteFaqCommand(id), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã xóa câu hỏi." : result.Error;
        return RedirectToPage();
    }
}
