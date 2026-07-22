using System.Text.Json;
using FluentValidation;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Products.Commands;

public record UpdateProductCommand(UpdateProductDto Dto) : IRequest<Result>;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Dto.Id).NotEmpty();
        RuleFor(x => x.Dto.Name).NotEmpty().WithMessage("Tên sản phẩm không được để trống.").MaximumLength(255);
        RuleFor(x => x.Dto.Price).GreaterThan(0).WithMessage("Giá sản phẩm phải lớn hơn 0.");
        RuleFor(x => x.Dto.Weight).GreaterThan(0).WithMessage("Cân nặng sản phẩm phải lớn hơn 0.");
        RuleFor(x => x.Dto.CategoryId).NotEmpty().WithMessage("Vui lòng chọn danh mục.");
        RuleForEach(x => x.Dto.NewImages).ChildRules(image =>
        {
            image.RuleFor(i => i.Stream).NotNull().WithMessage("Ảnh sản phẩm không hợp lệ.");
            image.RuleFor(i => i.FileName).NotEmpty().WithMessage("Tên file ảnh không hợp lệ.");
        });
    }
}

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly ISlugService _slugService;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;
    private readonly ICurrentAdminService _currentAdminService;

    public UpdateProductCommandHandler(
        IUnitOfWork unitOfWork,
        ICloudinaryService cloudinaryService,
        ISlugService slugService,
        IAuditService auditService,
        ICacheService cacheService,
        ICurrentAdminService currentAdminService)
    {
        _unitOfWork = unitOfWork;
        _cloudinaryService = cloudinaryService;
        _slugService = slugService;
        _auditService = auditService;
        _cacheService = cacheService;
        _currentAdminService = currentAdminService;
    }

    public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var product = await _unitOfWork.Products.GetByIdAsync(dto.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure("Không tìm thấy sản phẩm.");
        }

        var categoryExists = await _unitOfWork.Categories.ExistsAsync(c => c.Id == dto.CategoryId, cancellationToken);
        if (!categoryExists)
        {
            return Result.Failure("Danh mục không tồn tại.");
        }

        var oldValues = JsonSerializer.Serialize(new { product.Name, product.Price, product.Status });

        if (!string.Equals(product.Name, dto.Name, StringComparison.OrdinalIgnoreCase))
        {
            var baseSlug = _slugService.GenerateSlug(dto.Name);
            product.Slug = await _slugService.EnsureUniqueProductSlugAsync(baseSlug, product.Id, cancellationToken);
        }

        product.Name = dto.Name;
        product.ChineseName = dto.ChineseName;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Weight = dto.Weight;
        product.TaobaoUrl = dto.TaobaoUrl;
        product.EstimatedShippingTime = dto.EstimatedShippingTime;
        product.IsFeatured = dto.IsFeatured;
        product.Status = dto.Status;
        product.CategoryId = dto.CategoryId;

        foreach (var imageId in dto.ImageIdsToRemove)
        {
            var image = product.Images.FirstOrDefault(i => i.Id == imageId);
            if (image is null)
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(image.PublicId))
            {
                await _cloudinaryService.DeleteImageAsync(image.PublicId, cancellationToken);
            }

            _unitOfWork.ProductImages.SoftDelete(image, _currentAdminService.Email);
        }

        foreach (var image in dto.NewImages.OrderBy(i => i.SortOrder))
        {
            try
            {
                var uploadResult = await _cloudinaryService.UploadImageAsync(
                    image.Stream,
                    image.FileName,
                    "products",
                    cancellationToken);

                await _unitOfWork.ProductImages.AddAsync(new ProductImage
                {
                    ProductId = product.Id,
                    Url = uploadResult.Url,
                    PublicId = uploadResult.PublicId,
                    SortOrder = image.SortOrder,
                    IsPrimary = image.IsPrimary
                }, cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Update,
            "Product",
            product.Id,
            oldValues,
            JsonSerializer.Serialize(new { product.Name, product.Price, product.Status }),
            cancellationToken);

        await _cacheService.RemoveByPrefixAsync(AppConstants.CacheKeys.ProductBySlug, cancellationToken);
        await _cacheService.RemoveByPrefixAsync(AppConstants.CacheKeys.FeaturedProducts, cancellationToken);

        return Result.Success();
    }
}
