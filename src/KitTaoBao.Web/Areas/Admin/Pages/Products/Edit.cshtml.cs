using System.ComponentModel.DataAnnotations;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Application.Features.Categories.Queries;
using KitTaoBao.Application.Features.Products.Commands;
using KitTaoBao.Application.Features.Products.Queries;
using KitTaoBao.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Products;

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
    public decimal Weight { get; set; }

    [BindProperty]
    public string? TaobaoUrl { get; set; }

    [BindProperty]
    public string? EstimatedShippingTime { get; set; }

    [BindProperty]
    public bool IsFeatured { get; set; }

    [BindProperty]
    public ProductStatus Status { get; set; }

    [BindProperty]
    public Guid CategoryId { get; set; }

    [BindProperty]
    public List<Guid>? ImageIdsToRemove { get; set; }

    [BindProperty]
    public List<IFormFile>? NewImages { get; set; }

    public ProductDetailDto? Product { get; private set; }

    public List<CategoryListDto> Categories { get; private set; } = new();

    public List<string> Errors { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProductByIdQuery(id), cancellationToken);
        if (result.IsFailure || result.Value is null)
        {
            return NotFound();
        }

        Product = result.Value;
        ViewData["Title"] = $"Sửa sản phẩm — {Product.Name}";

        Id = Product.Id;
        Name = Product.Name;
        ChineseName = Product.ChineseName;
        Description = Product.Description;
        Price = Product.Price;
        Weight = Product.Weight;
        TaobaoUrl = Product.TaobaoUrl;
        EstimatedShippingTime = Product.EstimatedShippingTime;
        IsFeatured = Product.IsFeatured;
        Status = Product.Status;
        CategoryId = Product.CategoryId;

        await LoadCategoriesAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var existingResult = await _sender.Send(new GetProductByIdQuery(Id), cancellationToken);
        if (existingResult.IsFailure || existingResult.Value is null)
        {
            return NotFound();
        }

        Product = existingResult.Value;
        ViewData["Title"] = $"Sửa sản phẩm — {Product.Name}";
        await LoadCategoriesAsync(cancellationToken);

        if (!ModelState.IsValid)
        {
            Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Page();
        }

        var newImages = new List<ImageUploadDto>();
        if (NewImages is not null)
        {
            var startOrder = Product.Images.Count;
            for (var i = 0; i < NewImages.Count; i++)
            {
                var file = NewImages[i];
                if (file.Length <= 0)
                {
                    continue;
                }

                newImages.Add(new ImageUploadDto
                {
                    Stream = file.OpenReadStream(),
                    FileName = file.FileName,
                    SortOrder = startOrder + i,
                    IsPrimary = false
                });
            }
        }

        var dto = new UpdateProductDto
        {
            Id = Id,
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
            ImageIdsToRemove = ImageIdsToRemove ?? new(),
            NewImages = newImages
        };

        var result = await _sender.Send(new UpdateProductCommand(dto), cancellationToken);
        if (result.IsFailure)
        {
            Errors = result.Errors.ToList();
            return Page();
        }

        TempData["ToastSuccess"] = "Đã cập nhật sản phẩm.";
        return RedirectToPage("/Products/Index", new { area = "Admin" });
    }

    private async Task LoadCategoriesAsync(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCategoriesQuery(false), cancellationToken);
        Categories = result.Value ?? new();
    }
}
