using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Application.Features.Banners.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Banners;

public class CreateModel : PageModel
{
    private readonly ISender _sender;

    public CreateModel(ISender sender)
    {
        _sender = sender;
    }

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
    public bool IsActive { get; set; } = true;

    [BindProperty]
    public IFormFile? Image { get; set; }

    public List<string> Errors { get; private set; } = new();

    public void OnGet()
    {
        ViewData["Title"] = "Thêm banner";
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Thêm banner";

        if (Image is null || Image.Length == 0)
        {
            Errors.Add("Vui lòng chọn hình ảnh banner.");
        }

        if (!ModelState.IsValid || Errors.Count > 0)
        {
            Errors.AddRange(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Page();
        }

        var dto = new CreateBannerDto
        {
            Title = Title.Trim(),
            Subtitle = Subtitle,
            LinkUrl = LinkUrl,
            SortOrder = SortOrder,
            IsActive = IsActive,
            ImageStream = Image!.OpenReadStream(),
            ImageFileName = Image!.FileName
        };

        var result = await _sender.Send(new CreateBannerCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors.AddRange(result.Errors);
            return Page();
        }

        TempData["ToastSuccess"] = "Đã thêm banner mới.";
        return RedirectToPage("/Banners/Index", new { area = "Admin" });
    }
}
