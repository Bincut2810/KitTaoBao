using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Application.Features.Homepage.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Homepage;

public class CreateModel : PageModel
{
    private readonly ISender _sender;

    public CreateModel(ISender sender)
    {
        _sender = sender;
    }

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
    public bool IsActive { get; set; } = true;

    [BindProperty]
    public bool IsVisible { get; set; } = true;

    public List<string> Errors { get; private set; } = new();

    public void OnGet()
    {
        ViewData["Title"] = "Thêm mục nội dung";
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Thêm mục nội dung";
        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var dto = new CreateHomepageSectionDto
        {
            Key = Key.Trim(),
            Title = Title.Trim(),
            Content = Content,
            ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim(),
            SortOrder = SortOrder,
            IsActive = IsActive,
            IsVisible = IsVisible
        };

        var result = await _sender.Send(new CreateHomepageSectionCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã thêm mục nội dung mới.";
        return RedirectToPage("/Homepage/Index", new { area = "Admin" });
    }
}
