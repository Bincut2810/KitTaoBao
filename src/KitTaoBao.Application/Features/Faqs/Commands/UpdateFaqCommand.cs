using FluentValidation;
using KitTaoBao.Application.DTOs.Faq;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Faqs.Commands;

public record UpdateFaqCommand(UpdateFaqDto Dto) : IRequest<Result>;

public class UpdateFaqCommandValidator : AbstractValidator<UpdateFaqCommand>
{
    public UpdateFaqCommandValidator()
    {
        RuleFor(x => x.Dto.Id).NotEmpty();
        RuleFor(x => x.Dto.Question).NotEmpty().WithMessage("Câu hỏi không được để trống.").MaximumLength(500);
        RuleFor(x => x.Dto.Answer).NotEmpty().WithMessage("Câu trả lời không được để trống.");
    }
}

public class UpdateFaqCommandHandler : IRequestHandler<UpdateFaqCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public UpdateFaqCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(UpdateFaqCommand request, CancellationToken cancellationToken)
    {
        var faq = await _unitOfWork.Faqs.GetByIdAsync(request.Dto.Id, cancellationToken);
        if (faq is null)
        {
            return Result.Failure("Không tìm thấy câu hỏi.");
        }

        faq.Question = request.Dto.Question;
        faq.Answer = request.Dto.Answer;
        faq.SortOrder = request.Dto.SortOrder;
        faq.IsActive = request.Dto.IsActive;

        _unitOfWork.Faqs.Update(faq);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Update, "Faq", faq.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.Faqs, cancellationToken);

        return Result.Success();
    }
}
