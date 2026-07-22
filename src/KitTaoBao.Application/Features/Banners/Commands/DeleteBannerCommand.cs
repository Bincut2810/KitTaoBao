using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Banners.Commands;

public record DeleteBannerCommand(Guid Id) : IRequest<Result>;

public class DeleteBannerCommandValidator : AbstractValidator<DeleteBannerCommand>
{
    public DeleteBannerCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class DeleteBannerCommandHandler : IRequestHandler<DeleteBannerCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;
    private readonly ICurrentAdminService _currentAdminService;

    public DeleteBannerCommandHandler(
        IUnitOfWork unitOfWork,
        ICloudinaryService cloudinaryService,
        IAuditService auditService,
        ICacheService cacheService,
        ICurrentAdminService currentAdminService)
    {
        _unitOfWork = unitOfWork;
        _cloudinaryService = cloudinaryService;
        _auditService = auditService;
        _cacheService = cacheService;
        _currentAdminService = currentAdminService;
    }

    public async Task<Result> Handle(DeleteBannerCommand request, CancellationToken cancellationToken)
    {
        var banner = await _unitOfWork.Banners.GetByIdAsync(request.Id, cancellationToken);
        if (banner is null)
        {
            return Result.Failure("Không tìm thấy banner.");
        }

        if (!string.IsNullOrWhiteSpace(banner.PublicId))
        {
            await _cloudinaryService.DeleteImageAsync(banner.PublicId, cancellationToken);
        }

        _unitOfWork.Banners.SoftDelete(banner, _currentAdminService.Email);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Delete, "HomepageBanner", banner.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.HomepageBanners, cancellationToken);

        return Result.Success();
    }
}
