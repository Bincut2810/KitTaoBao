using FluentValidation;
using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Banners.Commands;

public record UpdateBannerCommand(UpdateBannerDto Dto) : IRequest<Result>;

public class UpdateBannerCommandValidator : AbstractValidator<UpdateBannerCommand>
{
    public UpdateBannerCommandValidator()
    {
        RuleFor(x => x.Dto.Id).NotEmpty();
        RuleFor(x => x.Dto.Title).NotEmpty().WithMessage("Vui lòng nhập tiêu đề banner.").MaximumLength(255);
    }
}

public class UpdateBannerCommandHandler : IRequestHandler<UpdateBannerCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public UpdateBannerCommandHandler(
        IUnitOfWork unitOfWork,
        ICloudinaryService cloudinaryService,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cloudinaryService = cloudinaryService;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(UpdateBannerCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var banner = await _unitOfWork.Banners.GetByIdAsync(dto.Id, cancellationToken);
        if (banner is null)
        {
            return Result.Failure("Không tìm thấy banner.");
        }

        if (dto.NewImageStream is not null && !string.IsNullOrWhiteSpace(dto.NewImageFileName))
        {
            if (!string.IsNullOrWhiteSpace(banner.PublicId))
            {
                await _cloudinaryService.DeleteImageAsync(banner.PublicId, cancellationToken);
            }

            try
            {
                var uploadResult = await _cloudinaryService.UploadImageAsync(
                    dto.NewImageStream,
                    dto.NewImageFileName,
                    "banners",
                    cancellationToken);

                banner.ImageUrl = uploadResult.Url;
                banner.PublicId = uploadResult.PublicId;
            }
            catch (InvalidOperationException ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        banner.Title = dto.Title;
        banner.Subtitle = dto.Subtitle;
        banner.LinkUrl = dto.LinkUrl;
        banner.SortOrder = dto.SortOrder;
        banner.IsActive = dto.IsActive;

        _unitOfWork.Banners.Update(banner);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Update, "HomepageBanner", banner.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.HomepageBanners, cancellationToken);

        return Result.Success();
    }
}
