using FluentValidation;
using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Banners.Commands;

public record CreateBannerCommand(CreateBannerDto Dto) : IRequest<Result<Guid>>;

public class CreateBannerCommandValidator : AbstractValidator<CreateBannerCommand>
{
    public CreateBannerCommandValidator()
    {
        RuleFor(x => x.Dto.Title).NotEmpty().WithMessage("Vui lòng nhập tiêu đề banner.").MaximumLength(255);
        RuleFor(x => x.Dto.ImageStream).NotNull().WithMessage("Vui lòng chọn ảnh banner.");
        RuleFor(x => x.Dto.ImageFileName).NotEmpty().WithMessage("Tên file ảnh không hợp lệ.");
    }
}

public class CreateBannerCommandHandler : IRequestHandler<CreateBannerCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public CreateBannerCommandHandler(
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

    public async Task<Result<Guid>> Handle(CreateBannerCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        Application.Interfaces.UploadResult uploadResult;
        try
        {
            uploadResult = await _cloudinaryService.UploadImageAsync(
                dto.ImageStream,
                dto.ImageFileName,
                "banners",
                cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<Guid>(ex.Message);
        }

        var banner = new HomepageBanner
        {
            Title = dto.Title,
            Subtitle = dto.Subtitle,
            ImageUrl = uploadResult.Url,
            PublicId = uploadResult.PublicId,
            LinkUrl = dto.LinkUrl,
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive
        };

        await _unitOfWork.Banners.AddAsync(banner, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Create, "HomepageBanner", banner.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.HomepageBanners, cancellationToken);

        return Result.Success(banner.Id);
    }
}
