using System.Text;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.Features.Orders.Commands;
using KitTaoBao.Application.Features.Orders.Queries;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Orders;

public class IndexModel : PageModel
{
    private const int PageSize = 20;

    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public OrderStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? FromDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? ToDate { get; set; }

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageNumber { get; set; } = 1;

    public PagedResult<OrderListDto> Orders { get; private set; } = PagedResult<OrderListDto>.Empty(1, PageSize);

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Đơn hàng";

        var pageNumber = PageNumber < 1 ? 1 : PageNumber;
        var paging = new PagedRequest { PageNumber = pageNumber, PageSize = PageSize };
        var result = await _sender.Send(
            new GetOrdersPagedQuery(paging, Status, Search, FromDate, ToDate, null),
            cancellationToken);
        Orders = result.Value ?? PagedResult<OrderListDto>.Empty(pageNumber, PageSize);
    }

    public async Task<IActionResult> OnPostConfirmPaymentAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ConfirmPaymentCommand(id, "Xác nhận thanh toán từ trang danh sách đơn hàng."), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã xác nhận thanh toán." : result.Error;
        return RedirectToPage(new { Search, Status, FromDate, ToDate, p = PageNumber });
    }

    public async Task<IActionResult> OnGetExportAsync(CancellationToken cancellationToken)
    {
        var paging = new PagedRequest { PageNumber = 1, PageSize = 1000 };
        var result = await _sender.Send(
            new GetOrdersPagedQuery(paging, Status, Search, FromDate, ToDate, null),
            cancellationToken);

        var sb = new StringBuilder();
        sb.AppendLine("Mã đơn,Khách hàng,SĐT,Trạng thái,Tổng tiền,Đặt cọc,Số SP,Ngày đặt");
        foreach (var order in result.Value?.Items ?? new List<OrderListDto>())
        {
            sb.AppendLine(string.Join(",", new[]
            {
                order.OrderNumber,
                Csv(order.CustomerName),
                order.CustomerPhone,
                order.Status.ToString(),
                order.TotalAmount.ToString("0"),
                order.DepositAmount.ToString("0"),
                order.ItemCount.ToString(),
                order.CreatedAt.ToString("yyyy-MM-dd HH:mm")
            }));
        }

        var bytes = new UTF8Encoding(true).GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"kittaobao-orders-{DateTime.UtcNow:yyyyMMddHHmm}.csv");
    }

    private static string Csv(string value) =>
        value.Contains(',') || value.Contains('"') ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
