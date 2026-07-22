using KitTaoBao.Application.DTOs.Faq;
using KitTaoBao.Application.Features.Faqs.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.Faq;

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
        ViewData["MetaDescription"] = "Giải đáp các thắc mắc thường gặp khi đặt hàng, thanh toán và vận chuyển tại KitTaoBao.";

        var result = await _sender.Send(new GetFaqsQuery(true), cancellationToken);
        Faqs = (result.Value ?? new List<FaqDto>()).OrderBy(f => f.SortOrder).ToList();
    }
}
