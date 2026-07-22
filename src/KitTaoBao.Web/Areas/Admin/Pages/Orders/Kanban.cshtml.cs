using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.Features.Orders.Commands;
using KitTaoBao.Application.Features.Orders.Queries;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Orders;

public class KanbanModel : PageModel
{
    public static readonly OrderStatus[] Columns =
    {
        OrderStatus.PendingPayment,
        OrderStatus.WaitingConfirmation,
        OrderStatus.Confirmed,
        OrderStatus.PurchasingFromTaobao,
        OrderStatus.InternationalShipping,
        OrderStatus.ReadyForDelivery,
        OrderStatus.Completed
    };

    private readonly ISender _sender;

    public KanbanModel(ISender sender)
    {
        _sender = sender;
    }

    public Dictionary<OrderStatus, List<OrderListDto>> Board { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Kanban đơn hàng";

        foreach (var status in Columns)
        {
            var result = await _sender.Send(new GetOrdersByStatusQuery(status), cancellationToken);
            Board[status] = (result.Value ?? new List<OrderListDto>()).Take(30).ToList();
        }
    }

    public record MoveRequest(Guid OrderId, string NewStatus);

    public async Task<IActionResult> OnPostMoveAsync([FromBody] MoveRequest request, CancellationToken cancellationToken)
    {
        if (request is null || !Enum.TryParse<OrderStatus>(request.NewStatus, true, out var newStatus))
        {
            return BadRequest(new { message = "Trạng thái không hợp lệ." });
        }

        var result = await _sender.Send(new UpdateOrderStatusCommand(request.OrderId, newStatus, "Cập nhật qua Kanban."), cancellationToken);
        if (result.IsFailure)
        {
            return BadRequest(new { message = result.Error });
        }

        return new JsonResult(new { success = true });
    }
}
