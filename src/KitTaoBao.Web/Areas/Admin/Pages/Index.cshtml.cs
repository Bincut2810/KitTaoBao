using KitTaoBao.Application.DTOs.Admin;
using KitTaoBao.Application.Features.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages;

public class IndexModel : PageModel
{
    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    public DashboardStatsDto Stats { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Tổng quan";

        var result = await _sender.Send(new GetDashboardStatsQuery(), cancellationToken);
        Stats = result.Value ?? new DashboardStatsDto();
    }
}
