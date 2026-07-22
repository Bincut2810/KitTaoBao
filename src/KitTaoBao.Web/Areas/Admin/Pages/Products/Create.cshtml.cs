using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Application.Features.Categories.Queries;
using KitTaoBao.Application.Features.Products.Commands;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Products;

public class CreateModel : PageModel
{
    private readonly ISender _sender;

    public CreateModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public string? ChineseName { get; set; }

    [BindProperty]
    public string? Description { get; set; }

    [BindProperty]
    [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0.")]
    public decimal Price { get; set; }

    [BindProperty]
    [Range(0.01, double.MaxValue, ErrorMessage = "Cân nặng phải lớn hơn 0.")]
    public decimal Weight { get; set; } = 0.5m;

    [BindProperty]
    public string? TaobaoUrl { get; set; }

    [BindProperty]
    public string? EstimatedShippingTime { get; set; } = "7-15 ngày";

    [BindProperty]
    public bool IsFeatured { get; set; }

    [BindProperty]
    public ProductStatus Status { get; set; } = ProductStatus.Active;

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
    public Guid CategoryId { get; set; }

    [BindProperty]
    public List<IFormFile>? Images { get; set; }

    public List<CategoryListDto> Categories { get; private set; } = new();

    public List<string> Errors { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Thêm sản phẩm";
        await LoadCategoriesAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Thêm sản phẩm";
        await LoadCategoriesAsync(cancellationToken);

        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var images = new List<ImageUploadDto>();
        if (Images is not null)
        {
            for (var i = 0; i < Images.Count; i++)
            {
                var file = Images[i];
                if (file.Length <= 0)
                {
                    continue;
                }

                images.Add(new ImageUploadDto
                {
                    Stream = file.OpenReadStream(),
                    FileName = file.FileName,
                    SortOrder = i,
                    IsPrimary = i == 0
                });
            }
        }

        var dto = new CreateProductDto
        {
            Name = Name.Trim(),
            ChineseName = string.IsNullOrWhiteSpace(ChineseName) ? null : ChineseName.Trim(),
            Description = Description,
            Price = Price,
            Weight = Weight,
            TaobaoUrl = string.IsNullOrWhiteSpace(TaobaoUrl) ? null : TaobaoUrl.Trim(),
            EstimatedShippingTime = EstimatedShippingTime,
            IsFeatured = IsFeatured,
            Status = Status,
            CategoryId = CategoryId,
            Images = images
        };

        var result = await _sender.Send(new CreateProductCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã tạo sản phẩm thành công.";
        return RedirectToPage("/Products/Index", new { area = "Admin" });
    }

    private async Task LoadCategoriesAsync(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCategoriesQuery(false), cancellationToken);
        Categories = result.Value ?? new();
    }
}
