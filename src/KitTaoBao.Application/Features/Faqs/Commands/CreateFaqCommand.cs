using FluentValidation;
using KitTaoBao.Application.DTOs.Faq;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Faqs.Commands;

public record CreateFaqCommand(CreateFaqDto Dto) : IRequest<Result<Guid>>;

public class CreateFaqCommandValidator : AbstractValidator<CreateFaqCommand>
{
    public CreateFaqCommandValidator()
    {
        RuleFor(x => x.Dto.Question).NotEmpty().WithMessage("Câu hỏi không được để trống.").MaximumLength(500);
        RuleFor(x => x.Dto.Answer).NotEmpty().WithMessage("Câu trả lời không được để trống.");
    }
}

public class CreateFaqCommandHandler : IRequestHandler<CreateFaqCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public CreateFaqCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<Result<Guid>> Handle(CreateFaqCommand request, CancellationToken cancellationToken)
    {
        var faq = new Faq
        {
            Question = request.Dto.Question,
            Answer = request.Dto.Answer,
            SortOrder = request.Dto.SortOrder,
            IsActive = request.Dto.IsActive
        };

        await _unitOfWork.Faqs.AddAsync(faq, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Create, "Faq", faq.Id, null, null, cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.Faqs, cancellationToken);

        return Result.Success(faq.Id);
    }
}
