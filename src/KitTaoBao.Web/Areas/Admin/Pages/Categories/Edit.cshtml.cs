using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.Features.Categories.Commands;
using KitTaoBao.Application.Features.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Categories;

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
    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public string? Description { get; set; }

    [BindProperty]
    public string? ImageUrl { get; set; }

    [BindProperty]
    public int SortOrder { get; set; }

    [BindProperty]
    public bool IsActive { get; set; }

    [BindProperty]
    public Guid? ParentId { get; set; }

    public List<CategoryListDto> Categories { get; private set; } = new();

    public List<string> Errors { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCategoryByIdQuery(id), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return NotFound();
        }

        var category = result.Value;
        ViewData["Title"] = $"Sửa danh mục — {category.Name}";

        Id = category.Id;
        Name = category.Name;
        Description = category.Description;
        ImageUrl = category.ImageUrl;
        SortOrder = category.SortOrder;
        IsActive = category.IsActive;
        ParentId = category.ParentId;

        await LoadCategoriesAsync(id, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Sửa danh mục";
        await LoadCategoriesAsync(Id, cancellationToken);

        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var dto = new UpdateCategoryDto
        {
            Id = Id,
            Name = Name.Trim(),
            Description = Description,
            ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim(),
            SortOrder = SortOrder,
            IsActive = IsActive,
            ParentId = ParentId
        };

        var result = await _sender.Send(new UpdateCategoryCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã cập nhật danh mục.";
        return RedirectToPage("/Categories/Index", new { area = "Admin" });
    }

    private async Task LoadCategoriesAsync(Guid excludeId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCategoriesQuery(false), cancellationToken);
        Categories = (result.Value ?? new()).Where(c => c.Id != excludeId).ToList();
    }
}
