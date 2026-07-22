using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.Features.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.Checkout;

public class SuccessModel : PageModel
{
    private readonly ISender _sender;

    public SuccessModel(ISender sender)
    {
        _sender = sender;
    }

    public OrderDetailDto? Order { get; private set; }

    public async Task<IActionResult> OnGetAsync(string orderNumber, CancellationToken cancellationToken)
    {
        var idString = HttpContext.Session.GetString($"order-access:{orderNumber}");
        if (!Guid.TryParse(idString, out var orderId))
        {
            return RedirectToPage("/Track/Index", new { orderNumber });
        }

        var result = await _sender.Send(new GetOrderByIdQuery(orderId), cancellationToken);
        if (result.IsFailure || result.Value is null
            || !string.Equals(result.Value.OrderNumber, orderNumber, StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToPage("/Track/Index", new { orderNumber });
        }

        Order = result.Value;
        ViewData["Title"] = $"Đặt hàng thành công — {orderNumber}";
        return Page();
    }
}
