using FluentValidation;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Homepage.Commands;

public record CreateHomepageSectionCommand(CreateHomepageSectionDto Dto) : IRequest<Result<Guid>>;

public class CreateHomepageSectionCommandValidator : AbstractValidator<CreateHomepageSectionCommand>
{
    public CreateHomepageSectionCommandValidator()
    {
        RuleFor(x => x.Dto.Key).NotEmpty().WithMessage("Vui lòng nhập mã định danh (key).").MaximumLength(100);
        RuleFor(x => x.Dto.Title).NotEmpty().WithMessage("Vui lòng nhập tiêu đề.").MaximumLength(255);
    }
}

public class CreateHomepageSectionCommandHandler : IRequestHandler<CreateHomepageSectionCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public CreateHomepageSectionCommandHandler(
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result<Guid>> Handle(CreateHomepageSectionCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var section = new HomepageSection
        {
            Key = dto.Key,
            Title = dto.Title,
            Content = dto.Content,
            ImageUrl = dto.ImageUrl,
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
            IsVisible = dto.IsVisible
        };

        await _unitOfWork.HomepageSections.AddAsync(section, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Create, "HomepageSection", section.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.HomepageSections, cancellationToken);

        return Result.Success(section.Id);
    }
}
