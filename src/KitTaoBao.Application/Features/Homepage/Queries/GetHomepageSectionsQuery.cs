using AutoMapper;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Homepage.Queries;

public record GetHomepageSectionsQuery : IRequest<Result<List<HomepageSectionDto>>>;

public class GetHomepageSectionsQueryHandler : IRequestHandler<GetHomepageSectionsQuery, Result<List<HomepageSectionDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetHomepageSectionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<HomepageSectionDto>>> Handle(
        GetHomepageSectionsQuery request,
        CancellationToken cancellationToken)
    {
        var sections = await _unitOfWork.HomepageSections.GetAllAsync(cancellationToken);
        var ordered = sections.OrderBy(s => s.SortOrder).ToList();
        return Result.Success(_mapper.Map<List<HomepageSectionDto>>(ordered));
    }
}
