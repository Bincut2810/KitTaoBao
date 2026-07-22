using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Homepage.Commands;

public record DeleteHomepageSectionCommand(Guid Id) : IRequest<Result>;

public class DeleteHomepageSectionCommandValidator : AbstractValidator<DeleteHomepageSectionCommand>
{
    public DeleteHomepageSectionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class DeleteHomepageSectionCommandHandler : IRequestHandler<DeleteHomepageSectionCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;
    private readonly ICurrentAdminService _currentAdminService;

    public DeleteHomepageSectionCommandHandler(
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

    public async Task<Result> Handle(DeleteHomepageSectionCommand request, CancellationToken cancellationToken)
    {
        var section = await _unitOfWork.HomepageSections.GetByIdAsync(request.Id, cancellationToken);
        if (section is null)
        {
            return Result.Failure("Không tìm thấy mục nội dung.");
        }

        _unitOfWork.HomepageSections.SoftDelete(section, _currentAdminService.Email);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Delete, "HomepageSection", section.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.HomepageSections, cancellationToken);

        return Result.Success();
    }
}
