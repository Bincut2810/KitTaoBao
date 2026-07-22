using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.Features.Categories.Commands;
using KitTaoBao.Application.Features.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Categories;

public class CreateModel : PageModel
{
    private readonly ISender _sender;

    public CreateModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public string? Description { get; set; }

    [BindProperty]
    public string? ImageUrl { get; set; }

    [BindProperty]
    public int SortOrder { get; set; }

    [BindProperty]
    public bool IsActive { get; set; } = true;

    [BindProperty]
    public Guid? ParentId { get; set; }

    public List<CategoryListDto> Categories { get; private set; } = new();

    public List<string> Errors { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Thêm danh mục";
        await LoadCategoriesAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Thêm danh mục";
        await LoadCategoriesAsync(cancellationToken);

        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var dto = new CreateCategoryDto
        {
            Name = Name.Trim(),
            Description = Description,
            ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim(),
            SortOrder = SortOrder,
            IsActive = IsActive,
            ParentId = ParentId
        };

        var result = await _sender.Send(new CreateCategoryCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã tạo danh mục thành công.";
        return RedirectToPage("/Categories/Index", new { area = "Admin" });
    }

    private async Task LoadCategoriesAsync(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCategoriesQuery(false), cancellationToken);
        Categories = result.Value ?? new();
    }
}
