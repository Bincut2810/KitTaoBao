using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.Features.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.Track;

public class IndexModel : PageModel
{
    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty(SupportsGet = true)]
    public string? OrderNumber { get; set; }

    [BindProperty]
    public string? PhoneNumber { get; set; }

    public TrackOrderResultDto? Order { get; private set; }

    public string? ErrorMessage { get; private set; }

    public bool HasSearched { get; private set; }

    public void OnGet()
    {
        ViewData["Title"] = "Theo dõi đơn hàng";
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Theo dõi đơn hàng";
        HasSearched = true;

        if (string.IsNullOrWhiteSpace(OrderNumber) || string.IsNullOrWhiteSpace(PhoneNumber))
        {
            ErrorMessage = "Vui lòng nhập đầy đủ mã đơn hàng và số điện thoại.";
            return Page();
        }

        var result = await _sender.Send(new TrackOrderQuery(OrderNumber.Trim(), PhoneNumber.Trim()), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            ErrorMessage = result.Error ?? "Không tìm thấy đơn hàng phù hợp với thông tin đã nhập.";
            return Page();
        }

        Order = result.Value;
        return Page();
    }
}
