using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Payments;
using KitTaoBao.Application.Features.Orders.Commands;
using KitTaoBao.Application.Features.Payments.Queries;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Payments;

public class IndexModel : PageModel
{
    private const int PageSize = 20;

    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty(SupportsGet = true)]
    public PaymentStatus? Status { get; set; }

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageNumber { get; set; } = 1;

    public PagedResult<PaymentDto> Payments { get; private set; } = PagedResult<PaymentDto>.Empty(1, PageSize);

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Thanh toán";
        var pageNumber = PageNumber < 1 ? 1 : PageNumber;
        var paging = new PagedRequest { PageNumber = pageNumber, PageSize = PageSize };
        var result = await _sender.Send(new GetPaymentsPagedQuery(paging, Status), cancellationToken);
        Payments = result.Value ?? PagedResult<PaymentDto>.Empty(pageNumber, PageSize);
    }

    public async Task<IActionResult> OnPostConfirmAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ConfirmPaymentCommand(orderId, "Xác nhận từ trang Thanh toán."), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã xác nhận thanh toán." : result.Error;
        return RedirectToPage(new { Status, p = PageNumber });
    }
}
