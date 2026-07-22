using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Faq;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Faqs.Queries;

public record GetFaqByIdQuery(Guid Id) : IRequest<Result<FaqDto>>;

public class GetFaqByIdQueryValidator : AbstractValidator<GetFaqByIdQuery>
{
    public GetFaqByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class GetFaqByIdQueryHandler : IRequestHandler<GetFaqByIdQuery, Result<FaqDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetFaqByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<FaqDto>> Handle(GetFaqByIdQuery request, CancellationToken cancellationToken)
    {
        var faq = await _unitOfWork.Faqs.GetByIdAsync(request.Id, cancellationToken);
        if (faq is null)
        {
            return Result.Failure<FaqDto>("Không tìm thấy câu hỏi.");
        }

        return Result.Success(_mapper.Map<FaqDto>(faq));
    }
}
