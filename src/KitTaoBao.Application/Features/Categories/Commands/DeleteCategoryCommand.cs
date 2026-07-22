using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Categories.Commands;

public record DeleteCategoryCommand(Guid Id) : IRequest<Result>;

public class DeleteCategoryCommandValidator : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;
    private readonly ICurrentAdminService _currentAdminService;

    public DeleteCategoryCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICacheService cacheService,
        ICurrentAdminService currentAdminService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _cacheService = cacheService;
        _currentAdminService = currentAdminService;
    }

    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id, cancellationToken);
        if (category is null)
        {
            return Result.Failure("Không tìm thấy danh mục.");
        }

        var hasProducts = await _unitOfWork.Products.ExistsAsync(p => p.CategoryId == category.Id, cancellationToken);
        if (hasProducts)
        {
            return Result.Failure("Không thể xóa danh mục đang có sản phẩm.");
        }

        var hasChildren = await _unitOfWork.Categories.ExistsAsync(c => c.ParentId == category.Id, cancellationToken);
        if (hasChildren)
        {
            return Result.Failure("Không thể xóa danh mục đang có danh mục con.");
        }

        _unitOfWork.Categories.SoftDelete(category, _currentAdminService.Email);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Delete, "Category", category.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.Categories, cancellationToken);

        return Result.Success();
    }
}
