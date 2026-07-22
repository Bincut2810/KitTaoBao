using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.Features.Orders.Commands;
using KitTaoBao.Application.Features.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Pages.Checkout;

public class PaymentModel : PageModel
{
    private readonly ISender _sender;

    public PaymentModel(ISender sender)
    {
        _sender = sender;
    }

    public string OrderNumber { get; private set; } = string.Empty;

    public OrderDetailDto? Order { get; private set; }

    public bool NeedsVerification { get; private set; }

    public string? VerifyError { get; private set; }

    [BindProperty]
    public string? PhoneNumber { get; set; }

    public async Task<IActionResult> OnGetAsync(string orderNumber, CancellationToken cancellationToken)
    {
        OrderNumber = orderNumber;
        await TryLoadFromSessionAsync(orderNumber, cancellationToken);
        NeedsVerification = Order is null;
        return Page();
    }

    public async Task<IActionResult> OnPostVerifyAsync(string orderNumber, CancellationToken cancellationToken)
    {
        OrderNumber = orderNumber;

        if (string.IsNullOrWhiteSpace(PhoneNumber))
        {
            NeedsVerification = true;
            VerifyError = "Vui lòng nhập số điện thoại đã dùng khi đặt hàng.";
            return Page();
        }

        var result = await _sender.Send(new TrackOrderQuery(orderNumber, PhoneNumber), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            NeedsVerification = true;
            VerifyError = result.Error ?? "Không tìm thấy đơn hàng. Vui lòng kiểm tra lại thông tin.";
            return Page();
        }

        HttpContext.Session.SetString($"order-access:{orderNumber}", result.Value.Id.ToString());
        Order = result.Value;
        NeedsVerification = false;
        return Page();
    }

    public async Task<IActionResult> OnPostConfirmTransferAsync(string orderNumber, IFormFile? screenshot, CancellationToken cancellationToken)
    {
        OrderNumber = orderNumber;
        await TryLoadFromSessionAsync(orderNumber, cancellationToken);

        if (Order is null)
        {
            NeedsVerification = true;
            return Page();
        }

        Stream? stream = null;
        string? fileName = null;
        if (screenshot is { Length: > 0 })
        {
            const long maxBytes = 5 * 1024 * 1024;
            var allowedContentTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "image/jpeg", "image/jpg", "image/png", "image/webp"
            };
            var extension = Path.GetExtension(screenshot.FileName)?.ToLowerInvariant();
            var allowedExtensions = new HashSet<string> { ".jpg", ".jpeg", ".png", ".webp" };

            if (screenshot.Length > maxBytes)
            {
                TempData["Error"] = "Ảnh chứng từ tối đa 5MB.";
                return RedirectToPage(new { orderNumber });
            }

            if (!allowedContentTypes.Contains(screenshot.ContentType)
                || string.IsNullOrWhiteSpace(extension)
                || !allowedExtensions.Contains(extension))
            {
                TempData["Error"] = "Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP.";
                return RedirectToPage(new { orderNumber });
            }

            stream = screenshot.OpenReadStream();
            fileName = screenshot.FileName;
        }

        var command = new SubmitPaymentTransferCommand(Order.Id, stream, fileName);
        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            TempData["Error"] = result.Error ?? "Không thể ghi nhận thông tin chuyển khoản.";
            return RedirectToPage(new { orderNumber });
        }

        return RedirectToPage("/Checkout/Success", new { orderNumber });
    }

    private async Task TryLoadFromSessionAsync(string orderNumber, CancellationToken cancellationToken)
    {
        var idString = HttpContext.Session.GetString($"order-access:{orderNumber}");
        if (!Guid.TryParse(idString, out var orderId))
        {
            return;
        }

        var result = await _sender.Send(new GetOrderByIdQuery(orderId), cancellationToken);
        if (result.IsSuccess
            && result.Value is not null
            && string.Equals(result.Value.OrderNumber, orderNumber, StringComparison.OrdinalIgnoreCase))
        {
            Order = result.Value;
        }
    }
}
