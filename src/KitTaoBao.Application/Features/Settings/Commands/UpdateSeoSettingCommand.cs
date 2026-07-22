using FluentValidation;
using KitTaoBao.Application.DTOs.Settings;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Settings.Commands;

public record UpdateSeoSettingCommand(SeoSettingDto Dto) : IRequest<Result>;

public class UpdateSeoSettingCommandValidator : AbstractValidator<UpdateSeoSettingCommand>
{
    public UpdateSeoSettingCommandValidator()
    {
        RuleFor(x => x.Dto.PageKey).NotEmpty();
        RuleFor(x => x.Dto.MetaTitle).NotEmpty().WithMessage("Vui lòng nhập meta title.").MaximumLength(255);
    }
}

public class UpdateSeoSettingCommandHandler : IRequestHandler<UpdateSeoSettingCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public UpdateSeoSettingCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(UpdateSeoSettingCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var existing = (await _unitOfWork.SeoSettings.FindAsync(
            s => s.PageKey == dto.PageKey,
            cancellationToken)).FirstOrDefault();

        if (existing is null)
        {
            await _unitOfWork.SeoSettings.AddAsync(new SeoSetting
            {
                PageKey = dto.PageKey,
                MetaTitle = dto.MetaTitle,
                MetaDescription = dto.MetaDescription,
                CanonicalUrl = dto.CanonicalUrl,
                OgImage = dto.OgImage,
                Keywords = dto.Keywords
            }, cancellationToken);
        }
        else
        {
            existing.MetaTitle = dto.MetaTitle;
            existing.MetaDescription = dto.MetaDescription;
            existing.CanonicalUrl = dto.CanonicalUrl;
            existing.OgImage = dto.OgImage;
            existing.Keywords = dto.Keywords;
            _unitOfWork.SeoSettings.Update(existing);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.SettingsChange, "SeoSetting", null, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.SeoSettings, cancellationToken);

        return Result.Success();
    }
}
