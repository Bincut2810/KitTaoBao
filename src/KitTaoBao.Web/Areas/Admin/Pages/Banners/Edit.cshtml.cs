using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Application.Features.Banners.Commands;
using KitTaoBao.Application.Features.Banners.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Banners;

public class EditModel : PageModel
{
    private readonly ISender _sender;

    public EditModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty]
    public Guid Id { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề banner.")]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    public string? Subtitle { get; set; }

    [BindProperty]
    public string? LinkUrl { get; set; }

    [BindProperty]
    public int SortOrder { get; set; }

    [BindProperty]
    public bool IsActive { get; set; }

    [BindProperty]
    public IFormFile? NewImage { get; set; }

    public string? CurrentImageUrl { get; private set; }

    public List<string> Errors { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetBannerByIdQuery(id), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Sửa banner";
        var banner = result.Value;
        Id = banner.Id;
        Title = banner.Title;
        Subtitle = banner.Subtitle;
        LinkUrl = banner.LinkUrl;
        SortOrder = banner.SortOrder;
        IsActive = banner.IsActive;
        CurrentImageUrl = banner.ImageUrl;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Sửa banner";

        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var dto = new UpdateBannerDto
        {
            Id = Id,
            Title = Title.Trim(),
            Subtitle = Subtitle,
            LinkUrl = LinkUrl,
            SortOrder = SortOrder,
            IsActive = IsActive,
            NewImageStream = NewImage is { Length: > 0 } ? NewImage.OpenReadStream() : null,
            NewImageFileName = NewImage is { Length: > 0 } ? NewImage.FileName : null
        };

        var result = await _sender.Send(new UpdateBannerCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã cập nhật banner.";
        return RedirectToPage("/Banners/Index", new { area = "Admin" });
    }
}
