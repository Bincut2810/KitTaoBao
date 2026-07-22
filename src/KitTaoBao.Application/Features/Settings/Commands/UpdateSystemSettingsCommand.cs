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

public record UpdateSystemSettingsCommand(List<SystemSettingDto> Settings) : IRequest<Result>;

public class UpdateSystemSettingsCommandValidator : AbstractValidator<UpdateSystemSettingsCommand>
{
    public UpdateSystemSettingsCommandValidator()
    {
        RuleFor(x => x.Settings).NotEmpty();
        RuleForEach(x => x.Settings).ChildRules(setting =>
        {
            setting.RuleFor(s => s.Key).NotEmpty();
            setting.RuleFor(s => s.Value).NotNull();
        });
    }
}

public class UpdateSystemSettingsCommandHandler : IRequestHandler<UpdateSystemSettingsCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public UpdateSystemSettingsCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(UpdateSystemSettingsCommand request, CancellationToken cancellationToken)
    {
        foreach (var settingDto in request.Settings)
        {
            var existing = (await _unitOfWork.SystemSettings.FindAsync(
                s => s.Key == settingDto.Key,
                cancellationToken)).FirstOrDefault();

            if (existing is null)
            {
                await _unitOfWork.SystemSettings.AddAsync(new SystemSetting
                {
                    Key = settingDto.Key,
                    Value = settingDto.Value,
                    Group = settingDto.Group,
                    Description = settingDto.Description
                }, cancellationToken);
            }
            else
            {
                existing.Value = settingDto.Value;
                existing.Group = settingDto.Group ?? existing.Group;
                existing.Description = settingDto.Description ?? existing.Description;
                _unitOfWork.SystemSettings.Update(existing);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.SettingsChange, "SystemSetting", null, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.SystemSettings, cancellationToken);

        return Result.Success();
    }
}
