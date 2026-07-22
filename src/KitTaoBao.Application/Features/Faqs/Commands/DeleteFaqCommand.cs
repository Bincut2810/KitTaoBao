using FluentValidation;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Faqs.Commands;

public record DeleteFaqCommand(Guid Id) : IRequest<Result>;

public class DeleteFaqCommandValidator : AbstractValidator<DeleteFaqCommand>
{
    public DeleteFaqCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class DeleteFaqCommandHandler : IRequestHandler<DeleteFaqCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;
    private readonly ICurrentAdminService _currentAdminService;

    public DeleteFaqCommandHandler(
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

    public async Task<Result> Handle(DeleteFaqCommand request, CancellationToken cancellationToken)
    {
        var faq = await _unitOfWork.Faqs.GetByIdAsync(request.Id, cancellationToken);
        if (faq is null)
        {
            return Result.Failure("Không tìm thấy câu hỏi.");
        }

        _unitOfWork.Faqs.SoftDelete(faq, _currentAdminService.Email);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Delete, "Faq", faq.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.Faqs, cancellationToken);

        return Result.Success();
    }
}
