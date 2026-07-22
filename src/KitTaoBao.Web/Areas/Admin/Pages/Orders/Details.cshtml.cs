using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.Features.Orders.Commands;
using KitTaoBao.Application.Features.Orders.Queries;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Orders;

public class DetailsModel : PageModel
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.PendingPayment] = new[] { OrderStatus.WaitingConfirmation, OrderStatus.Cancelled },
        [OrderStatus.WaitingConfirmation] = new[] { OrderStatus.Confirmed, OrderStatus.PendingPayment, OrderStatus.Cancelled },
        [OrderStatus.Confirmed] = new[] { OrderStatus.PurchasingFromTaobao, OrderStatus.Cancelled },
        [OrderStatus.PurchasingFromTaobao] = new[] { OrderStatus.InternationalShipping, OrderStatus.Cancelled },
        [OrderStatus.InternationalShipping] = new[] { OrderStatus.ReadyForDelivery, OrderStatus.Cancelled },
        [OrderStatus.ReadyForDelivery] = new[] { OrderStatus.Completed, OrderStatus.Cancelled },
        [OrderStatus.Completed] = Array.Empty<OrderStatus>(),
        [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
    };

    private readonly ISender _sender;

    public DetailsModel(ISender sender)
    {
        _sender = sender;
    }

    public OrderDetailDto? Order { get; private set; }

    public OrderStatus[] NextStatuses =>
        Order is not null && AllowedTransitions.TryGetValue(Order.Status, out var next) ? next : Array.Empty<OrderStatus>();

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetOrderByIdQuery(id), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return NotFound();
        }

        Order = result.Value;
        ViewData["Title"] = $"Đơn hàng #{Order.OrderNumber}";
        return Page();
    }

    public async Task<IActionResult> OnPostConfirmPaymentAsync(Guid id, string? note, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ConfirmPaymentCommand(id, note), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã xác nhận thanh toán." : result.Error;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(Guid id, OrderStatus newStatus, string? note, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new UpdateOrderStatusCommand(id, newStatus, note), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã cập nhật trạng thái đơn hàng." : result.Error;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostCancelAsync(Guid id, string? reason, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CancelOrderCommand(id, reason), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã hủy đơn hàng." : result.Error;
        return RedirectToPage(new { id });
    }
}
