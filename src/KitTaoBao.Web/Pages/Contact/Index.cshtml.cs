using KitTaoBao.Application.DTOs.Contact;
using KitTaoBao.Application.Features.Contact.Commands;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace KitTaoBao.Web.Pages.Contact;

public class IndexModel : PageModel
{
    private readonly ISender _sender;
    private readonly ISettingsService _settingsService;

    public IndexModel(ISender sender, ISettingsService settingsService)
    {
        _sender = sender;
        _settingsService = settingsService;
    }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string? Phone { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập chủ đề.")]
    public string Subject { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập nội dung.")]
    public string Message { get; set; } = string.Empty;

    public bool Submitted { get; private set; }

    public List<string> Errors { get; private set; } = new();

    public string ContactPhone { get; private set; } = string.Empty;

    public string ContactEmail { get; private set; } = string.Empty;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Liên hệ";
        ViewData["MetaDescription"] = "Liên hệ với KitTaoBao qua hotline, email hoặc form trực tuyến để được hỗ trợ đặt hàng Taobao.";
        await LoadContactInfoAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        await LoadContactInfoAsync(cancellationToken);

        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var dto = new CreateContactMessageDto
        {
            Name = Name.Trim(),
            Email = Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(Phone) ? null : Phone.Trim(),
            Subject = Subject.Trim(),
            Message = Message.Trim()
        };

        var result = await _sender.Send(new CreateContactMessageCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        Submitted = true;
        Name = string.Empty;
        Email = string.Empty;
        Phone = null;
        Subject = string.Empty;
        Message = string.Empty;
        return Page();
    }

    private async Task LoadContactInfoAsync(CancellationToken cancellationToken)
    {
        ContactPhone = await _settingsService.GetValueAsync(AppConstants.SystemSettingKeys.ContactPhone, "0901234567", cancellationToken);
        ContactEmail = await _settingsService.GetValueAsync(AppConstants.SystemSettingKeys.ContactEmail, "hello@kittaobao.com", cancellationToken);
    }
}
