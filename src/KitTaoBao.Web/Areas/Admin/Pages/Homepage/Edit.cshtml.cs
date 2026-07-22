using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Application.Features.Homepage.Commands;
using KitTaoBao.Application.Features.Homepage.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Homepage;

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
    [Required(ErrorMessage = "Vui lòng nhập key.")]
    public string Key { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề.")]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    public new string? Content { get; set; }

    [BindProperty]
    public string? ImageUrl { get; set; }

    [BindProperty]
    public int SortOrder { get; set; }

    [BindProperty]
    public bool IsActive { get; set; }

    [BindProperty]
    public bool IsVisible { get; set; }

    public List<string> Errors { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetHomepageSectionByIdQuery(id), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Sửa mục nội dung";
        var section = result.Value;
        Id = section.Id;
        Key = section.Key;
        Title = section.Title;
        Content = section.Content;
        ImageUrl = section.ImageUrl;
        SortOrder = section.SortOrder;
        IsActive = section.IsActive;
        IsVisible = section.IsVisible;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Sửa mục nội dung";
        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var dto = new UpdateHomepageSectionDto
        {
            Id = Id,
            Key = Key.Trim(),
            Title = Title.Trim(),
            Content = Content,
            ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim(),
            SortOrder = SortOrder,
            IsActive = IsActive,
            IsVisible = IsVisible
        };

        var result = await _sender.Send(new UpdateHomepageSectionCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã cập nhật mục nội dung.";
        return RedirectToPage("/Homepage/Index", new { area = "Admin" });
    }
}
