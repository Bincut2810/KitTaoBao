using System.Text.Json;
using FluentValidation;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Categories.Commands;

public record UpdateCategoryCommand(UpdateCategoryDto Dto) : IRequest<Result>;

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Dto.Id).NotEmpty();
        RuleFor(x => x.Dto.Name).NotEmpty().WithMessage("Tên danh mục không được để trống.").MaximumLength(255);
        RuleFor(x => x.Dto).Must(d => d.ParentId != d.Id).WithMessage("Danh mục không thể là cha của chính nó.");
    }
}

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISlugService _slugService;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public UpdateCategoryCommandHandler(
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

    public async Task<Result> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var category = await _unitOfWork.Categories.GetByIdAsync(dto.Id, cancellationToken);
        if (category is null)
        {
            return Result.Failure("Không tìm thấy danh mục.");
        }

        if (dto.ParentId.HasValue)
        {
            if (dto.ParentId.Value == dto.Id)
            {
                return Result.Failure("Danh mục không thể là cha của chính nó.");
            }

            var parentExists = await _unitOfWork.Categories.ExistsAsync(c => c.Id == dto.ParentId.Value, cancellationToken);
            if (!parentExists)
            {
                return Result.Failure("Danh mục cha không tồn tại.");
            }
        }

        var oldValues = JsonSerializer.Serialize(new { category.Name, category.IsActive });

        if (!string.Equals(category.Name, dto.Name, StringComparison.OrdinalIgnoreCase))
        {
            var baseSlug = _slugService.GenerateSlug(dto.Name);
            category.Slug = await _slugService.EnsureUniqueCategorySlugAsync(baseSlug, category.Id, cancellationToken);
        }

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.ImageUrl = dto.ImageUrl;
        category.SortOrder = dto.SortOrder;
        category.IsActive = dto.IsActive;
        category.ParentId = dto.ParentId;

        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Update,
            "Category",
            category.Id,
            oldValues,
            JsonSerializer.Serialize(new { category.Name, category.IsActive }),
            cancellationToken);

        await _cacheService.RemoveAsync(AppConstants.CacheKeys.Categories, cancellationToken);

        return Result.Success();
    }
}
