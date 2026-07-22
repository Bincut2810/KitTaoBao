using FluentValidation;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Homepage.Commands;

public record UpdateHomepageSectionCommand(UpdateHomepageSectionDto Dto) : IRequest<Result>;

public class UpdateHomepageSectionCommandValidator : AbstractValidator<UpdateHomepageSectionCommand>
{
    public UpdateHomepageSectionCommandValidator()
    {
        RuleFor(x => x.Dto.Id).NotEmpty();
        RuleFor(x => x.Dto.Key).NotEmpty().WithMessage("Vui lòng nhập mã định danh (key).").MaximumLength(100);
        RuleFor(x => x.Dto.Title).NotEmpty().WithMessage("Vui lòng nhập tiêu đề.").MaximumLength(255);
    }
}

public class UpdateHomepageSectionCommandHandler : IRequestHandler<UpdateHomepageSectionCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public UpdateHomepageSectionCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(UpdateHomepageSectionCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var section = await _unitOfWork.HomepageSections.GetByIdAsync(dto.Id, cancellationToken);
        if (section is null)
        {
            return Result.Failure("Không tìm thấy mục nội dung.");
        }

        section.Key = dto.Key;
        section.Title = dto.Title;
        section.Content = dto.Content;
        section.ImageUrl = dto.ImageUrl;
        section.SortOrder = dto.SortOrder;
        section.IsActive = dto.IsActive;
        section.IsVisible = dto.IsVisible;

        _unitOfWork.HomepageSections.Update(section);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Update, "HomepageSection", section.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.HomepageSections, cancellationToken);

        return Result.Success();
    }
}
