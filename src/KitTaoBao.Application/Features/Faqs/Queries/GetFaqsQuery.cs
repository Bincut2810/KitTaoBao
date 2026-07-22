using AutoMapper;
using KitTaoBao.Application.DTOs.Faq;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Faqs.Queries;

public record GetFaqsQuery(bool ActiveOnly = false) : IRequest<Result<List<FaqDto>>>;

public class GetFaqsQueryHandler : IRequestHandler<GetFaqsQuery, Result<List<FaqDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetFaqsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<FaqDto>>> Handle(GetFaqsQuery request, CancellationToken cancellationToken)
    {
        var faqs = request.ActiveOnly
            ? await _unitOfWork.Faqs.FindAsync(f => f.IsActive, cancellationToken)
            : await _unitOfWork.Faqs.GetAllAsync(cancellationToken);

        var sorted = faqs.OrderBy(f => f.SortOrder).ToList();
        var dtos = _mapper.Map<List<FaqDto>>(sorted);

        return Result.Success(dtos);
    }
}
