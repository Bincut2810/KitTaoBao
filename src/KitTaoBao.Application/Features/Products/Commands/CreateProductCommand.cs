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

public record CreateProductCommand(CreateProductDto Dto) : IRequest<Result<Guid>>;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Dto.Name).NotEmpty().WithMessage("Tên sản phẩm không được để trống.").MaximumLength(255);
        RuleFor(x => x.Dto.ChineseName).MaximumLength(255);
        RuleFor(x => x.Dto.Price).GreaterThan(0).WithMessage("Giá sản phẩm phải lớn hơn 0.");
        RuleFor(x => x.Dto.Weight).GreaterThan(0).WithMessage("Cân nặng sản phẩm phải lớn hơn 0.");
        RuleFor(x => x.Dto.CategoryId).NotEmpty().WithMessage("Vui lòng chọn danh mục.");
        RuleForEach(x => x.Dto.Images).ChildRules(image =>
        {
            image.RuleFor(i => i.Stream).NotNull().WithMessage("Ảnh sản phẩm không hợp lệ.");
            image.RuleFor(i => i.FileName).NotEmpty().WithMessage("Tên file ảnh không hợp lệ.");
        });
    }
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly ISlugService _slugService;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public CreateProductCommandHandler(
        IUnitOfWork unitOfWork,
        ICloudinaryService cloudinaryService,
        ISlugService slugService,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cloudinaryService = cloudinaryService;
        _slugService = slugService;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var categoryExists = await _unitOfWork.Categories.ExistsAsync(c => c.Id == dto.CategoryId, cancellationToken);
        if (!categoryExists)
        {
            return Result.Failure<Guid>("Danh mục không tồn tại.");
        }

        var baseSlug = _slugService.GenerateSlug(dto.Name);
        var slug = await _slugService.EnsureUniqueProductSlugAsync(baseSlug, null, cancellationToken);

        var product = new Product
        {
            Name = dto.Name,
            ChineseName = dto.ChineseName,
            Slug = slug,
            Description = dto.Description,
            Price = dto.Price,
            Weight = dto.Weight,
            TaobaoUrl = dto.TaobaoUrl,
            EstimatedShippingTime = dto.EstimatedShippingTime,
            IsFeatured = dto.IsFeatured,
            Status = dto.Status,
            CategoryId = dto.CategoryId
        };

        foreach (var image in dto.Images.OrderBy(i => i.SortOrder))
        {
            try
            {
                var uploadResult = await _cloudinaryService.UploadImageAsync(
                    image.Stream,
                    image.FileName,
                    "products",
                    cancellationToken);

                product.Images.Add(new ProductImage
                {
                    ProductId = product.Id,
                    Url = uploadResult.Url,
                    PublicId = uploadResult.PublicId,
                    SortOrder = image.SortOrder,
                    IsPrimary = image.IsPrimary
                });
            }
            catch (InvalidOperationException ex)
            {
                return Result.Failure<Guid>(ex.Message);
            }
        }

        if (product.Images.Count > 0 && product.Images.All(i => !i.IsPrimary))
        {
            product.Images.First().IsPrimary = true;
        }

        await _unitOfWork.Products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Create,
            "Product",
            product.Id,
            null,
            JsonSerializer.Serialize(new { product.Name, product.Slug, product.Price }),
            cancellationToken);

        await _cacheService.RemoveByPrefixAsync(AppConstants.CacheKeys.FeaturedProducts, cancellationToken);

        return Result.Success(product.Id);
    }
}
