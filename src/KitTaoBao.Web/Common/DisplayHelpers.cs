using System.Globalization;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Web.Common;

/// <summary>
/// Presentation-only helpers shared across Razor views (Vietnamese labels, VND formatting,
/// badge/status styling). Kept in the Web layer since these are purely UI concerns.
/// </summary>
public static class DisplayHelpers
{
    private static readonly CultureInfo VnCulture = CultureInfo.GetCultureInfo("vi-VN");

    public static string ToVnd(this decimal amount) =>
        $"{amount.ToString("N0", VnCulture)} ₫";

    public static string ToVnd(this decimal? amount) =>
        amount.HasValue ? amount.Value.ToVnd() : "—";

    public static string ToVnDate(this DateTime dateTime) =>
        dateTime.ToLocalTime().ToString("dd/MM/yyyy HH:mm", VnCulture);

    public static string ToVnDateShort(this DateTime dateTime) =>
        dateTime.ToLocalTime().ToString("dd/MM/yyyy", VnCulture);

    public static string DisplayName(this OrderStatus status) => status switch
    {
        OrderStatus.PendingPayment => "Chờ thanh toán",
        OrderStatus.WaitingConfirmation => "Chờ xác nhận",
        OrderStatus.Confirmed => "Đã xác nhận",
        OrderStatus.PurchasingFromTaobao => "Đang mua hàng Taobao",
        OrderStatus.InternationalShipping => "Đang vận chuyển quốc tế",
        OrderStatus.ReadyForDelivery => "Sẵn sàng giao hàng",
        OrderStatus.Completed => "Hoàn tất",
        OrderStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };

    public static string Description(this OrderStatus status) => status switch
    {
        OrderStatus.PendingPayment => "Đơn hàng đang chờ bạn chuyển khoản đặt cọc.",
        OrderStatus.WaitingConfirmation => "Chúng tôi đang xác nhận thông tin chuyển khoản của bạn.",
        OrderStatus.Confirmed => "Đã xác nhận thanh toán, đơn hàng sẽ được xử lý.",
        OrderStatus.PurchasingFromTaobao => "KitTaoBao đang tiến hành mua hàng trên Taobao.",
        OrderStatus.InternationalShipping => "Hàng đang trên đường vận chuyển quốc tế về Việt Nam.",
        OrderStatus.ReadyForDelivery => "Hàng đã về kho, đang chuẩn bị giao đến bạn.",
        OrderStatus.Completed => "Đơn hàng đã hoàn tất. Cảm ơn bạn đã tin tưởng KitTaoBao!",
        OrderStatus.Cancelled => "Đơn hàng đã bị hủy.",
        _ => string.Empty
    };

    public static string BadgeClass(this OrderStatus status) => status switch
    {
        OrderStatus.PendingPayment => "badge-warning",
        OrderStatus.WaitingConfirmation => "badge-info",
        OrderStatus.Confirmed => "badge-gold",
        OrderStatus.PurchasingFromTaobao => "badge-gold",
        OrderStatus.InternationalShipping => "badge-info",
        OrderStatus.ReadyForDelivery => "badge-success",
        OrderStatus.Completed => "badge-success",
        OrderStatus.Cancelled => "badge-danger",
        _ => "badge"
    };

    public static string DisplayName(this PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "Chờ chuyển khoản",
        PaymentStatus.AwaitingConfirmation => "Chờ xác nhận",
        PaymentStatus.Confirmed => "Đã xác nhận",
        PaymentStatus.Rejected => "Bị từ chối",
        PaymentStatus.Expired => "Đã hết hạn",
        _ => status.ToString()
    };

    public static string BadgeClass(this PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "badge-warning",
        PaymentStatus.AwaitingConfirmation => "badge-info",
        PaymentStatus.Confirmed => "badge-success",
        PaymentStatus.Rejected => "badge-danger",
        PaymentStatus.Expired => "badge-danger",
        _ => "badge"
    };

    public static string DisplayName(this ProductStatus status) => status switch
    {
        ProductStatus.Draft => "Bản nháp",
        ProductStatus.Active => "Đang bán",
        ProductStatus.Inactive => "Ngừng bán",
        ProductStatus.OutOfStock => "Hết hàng",
        _ => status.ToString()
    };

    public static string BadgeClass(this ProductStatus status) => status switch
    {
        ProductStatus.Draft => "badge",
        ProductStatus.Active => "badge-success",
        ProductStatus.Inactive => "badge-danger",
        ProductStatus.OutOfStock => "badge-warning",
        _ => "badge"
    };

    public static readonly (OrderStatus Status, string Icon)[] OrderTimelineSteps =
    {
        (OrderStatus.PendingPayment, "1"),
        (OrderStatus.WaitingConfirmation, "2"),
        (OrderStatus.Confirmed, "3"),
        (OrderStatus.PurchasingFromTaobao, "4"),
        (OrderStatus.InternationalShipping, "5"),
        (OrderStatus.ReadyForDelivery, "6"),
        (OrderStatus.Completed, "7")
    };
}
