using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Products.Commands;

public record ToggleFeaturedCommand(Guid Id) : IRequest<Result>;

public class ToggleFeaturedCommandValidator : AbstractValidator<ToggleFeaturedCommand>
{
    public ToggleFeaturedCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class ToggleFeaturedCommandHandler : IRequestHandler<ToggleFeaturedCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public ToggleFeaturedCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(ToggleFeaturedCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure("Không tìm thấy sản phẩm.");
        }

        product.IsFeatured = !product.IsFeatured;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Update, "Product", product.Id, null, null, cancellationToken);
        await _cacheService.RemoveByPrefixAsync(AppConstants.CacheKeys.FeaturedProducts, cancellationToken);

        return Result.Success();
    }
}
