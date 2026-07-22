using System.Text.Json;
using FluentValidation;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Categories.Commands;

public record CreateCategoryCommand(CreateCategoryDto Dto) : IRequest<Result<Guid>>;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Dto.Name).NotEmpty().WithMessage("Tên danh mục không được để trống.").MaximumLength(255);
    }
}

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISlugService _slugService;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public CreateCategoryCommandHandler(
        IUnitOfWork unitOfWork,
        ISlugService slugService,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _slugService = slugService;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result<Guid>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        if (dto.ParentId.HasValue)
        {
            var parentExists = await _unitOfWork.Categories.ExistsAsync(c => c.Id == dto.ParentId.Value, cancellationToken);
            if (!parentExists)
            {
                return Result.Failure<Guid>("Danh mục cha không tồn tại.");
            }
        }

        var baseSlug = _slugService.GenerateSlug(dto.Name);
        var slug = await _slugService.EnsureUniqueCategorySlugAsync(baseSlug, null, cancellationToken);

        var category = new Category
        {
            Name = dto.Name,
            Slug = slug,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
            ParentId = dto.ParentId
        };

        await _unitOfWork.Categories.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Create,
            "Category",
            category.Id,
            null,
            JsonSerializer.Serialize(new { category.Name, category.Slug }),
            cancellationToken);

        await _cacheService.RemoveAsync(AppConstants.CacheKeys.Categories, cancellationToken);

        return Result.Success(category.Id);
    }
}
