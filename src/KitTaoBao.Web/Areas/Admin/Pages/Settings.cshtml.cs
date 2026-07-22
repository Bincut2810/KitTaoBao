using KitTaoBao.Application.DTOs.Settings;
using KitTaoBao.Application.Features.Settings.Commands;
using KitTaoBao.Application.Features.Settings.Queries;
using KitTaoBao.Application.Options;
using KitTaoBao.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace KitTaoBao.Web.Areas.Admin.Pages;

public class SettingsModel : PageModel
{
    private readonly ISender _sender;
    private readonly PaymentOptions _payment;

    public SettingsModel(ISender sender, IOptions<PaymentOptions> paymentOptions)
    {
        _sender = sender;
        _payment = paymentOptions.Value;
    }

    public PaymentOptions Payment => _payment;

    public List<SystemSettingDto> SystemSettings { get; private set; } = new();

    public List<SeoSettingDto> SeoSettings { get; private set; } = new();

    public string Setting(string key, string defaultValue = "") =>
        SystemSettings.FirstOrDefault(s => s.Key == key)?.Value ?? defaultValue;

    public static readonly (string Key, string Label)[] SeoPageKeys =
    {
        (AppConstants.SeoPageKeys.Home, "Trang chủ"),
        (AppConstants.SeoPageKeys.Products, "Sản phẩm"),
        (AppConstants.SeoPageKeys.ProductDetail, "Chi tiết sản phẩm"),
        (AppConstants.SeoPageKeys.About, "Giới thiệu"),
        (AppConstants.SeoPageKeys.Contact, "Liên hệ"),
        (AppConstants.SeoPageKeys.Faq, "Câu hỏi thường gặp")
    };

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostSaveGeneralAsync(
        string siteName,
        string? siteDescription,
        string contactEmail,
        string contactPhone,
        string? announcementText,
        bool announcementEnabled,
        decimal depositPercentage,
        decimal shippingFeePerKg,
        decimal exchangeRateCnyVnd,
        CancellationToken cancellationToken)
    {
        var settings = new List<SystemSettingDto>
        {
            new() { Key = AppConstants.SystemSettingKeys.SiteName, Value = siteName, Group = "general" },
            new() { Key = AppConstants.SystemSettingKeys.SiteDescription, Value = siteDescription ?? string.Empty, Group = "general" },
            new() { Key = AppConstants.SystemSettingKeys.ContactEmail, Value = contactEmail, Group = "general" },
            new() { Key = AppConstants.SystemSettingKeys.ContactPhone, Value = contactPhone, Group = "general" },
            new() { Key = "announcement.text", Value = announcementText ?? string.Empty, Group = "general" },
            new() { Key = "announcement.enabled", Value = announcementEnabled.ToString(), Group = "general" },
            new() { Key = AppConstants.SystemSettingKeys.DepositPercentage, Value = depositPercentage.ToString(), Group = "order" },
            new() { Key = AppConstants.SystemSettingKeys.ShippingFeePerKg, Value = shippingFeePerKg.ToString(), Group = "order" },
            new() { Key = "pricing.exchange-rate-cny-vnd", Value = exchangeRateCnyVnd.ToString(), Group = "order" }
        };

        var result = await _sender.Send(new UpdateSystemSettingsCommand(settings), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã lưu cài đặt chung." : result.Error;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSaveAnalyticsAsync(
        string? googleAnalyticsId,
        string? facebookPixelId,
        CancellationToken cancellationToken)
    {
        var settings = new List<SystemSettingDto>
        {
            new() { Key = "analytics.google-analytics-id", Value = googleAnalyticsId ?? string.Empty, Group = "analytics" },
            new() { Key = "analytics.facebook-pixel-id", Value = facebookPixelId ?? string.Empty, Group = "analytics" }
        };

        var result = await _sender.Send(new UpdateSystemSettingsCommand(settings), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã lưu cài đặt Analytics." : result.Error;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSaveSocialAsync(
        string? zalo,
        string? messenger,
        string? facebook,
        CancellationToken cancellationToken)
    {
        var settings = new List<SystemSettingDto>
        {
            new() { Key = "social.zalo", Value = zalo ?? string.Empty, Group = "social" },
            new() { Key = "social.messenger", Value = messenger ?? string.Empty, Group = "social" },
            new() { Key = "social.facebook", Value = facebook ?? string.Empty, Group = "social" }
        };

        var result = await _sender.Send(new UpdateSystemSettingsCommand(settings), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã lưu liên kết mạng xã hội." : result.Error;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSaveSeoAsync(
        string pageKey,
        string metaTitle,
        string? metaDescription,
        string? canonicalUrl,
        string? ogImage,
        string? keywords,
        CancellationToken cancellationToken)
    {
        var dto = new SeoSettingDto
        {
            PageKey = pageKey,
            MetaTitle = metaTitle,
            MetaDescription = metaDescription,
            CanonicalUrl = canonicalUrl,
            OgImage = ogImage,
            Keywords = keywords
        };

        var result = await _sender.Send(new UpdateSeoSettingCommand(dto), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? $"Đã lưu SEO cho trang \"{pageKey}\"." : result.Error;

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleMaintenanceAsync(bool enabled, CancellationToken cancellationToken)
    {
        var settings = new List<SystemSettingDto>
        {
            new() { Key = "site.maintenance_mode", Value = enabled.ToString(), Group = "general" }
        };

        var result = await _sender.Send(new UpdateSystemSettingsCommand(settings), cancellationToken);
        TempData[result.IsSuccess ? "ToastSuccess" : "ToastError"] =
            result.IsSuccess ? "Đã cập nhật chế độ bảo trì." : result.Error;

        return RedirectToPage();
    }

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        var systemResult = await _sender.Send(new GetSystemSettingsQuery(), cancellationToken);
        if (systemResult.IsSuccess && systemResult.Value is not null)
        {
            SystemSettings = systemResult.Value;
        }

        var seoResult = await _sender.Send(new GetSeoSettingsQuery(), cancellationToken);
        if (seoResult.IsSuccess && seoResult.Value is not null)
        {
            SeoSettings = seoResult.Value;
        }
    }
}
