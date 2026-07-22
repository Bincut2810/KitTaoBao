using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Products.Commands;

public record DeleteProductCommand(Guid Id) : IRequest<Result>;

public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;
    private readonly ICurrentAdminService _currentAdminService;

    public DeleteProductCommandHandler(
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

    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure("Không tìm thấy sản phẩm.");
        }

        _unitOfWork.Products.SoftDelete(product, _currentAdminService.Email);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Delete, "Product", product.Id, null, null, cancellationToken);
        await _cacheService.RemoveByPrefixAsync(AppConstants.CacheKeys.FeaturedProducts, cancellationToken);

        return Result.Success();
    }
}
