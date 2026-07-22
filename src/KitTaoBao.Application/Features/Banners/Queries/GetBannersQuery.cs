using AutoMapper;
using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Banners.Queries;

public record GetBannersQuery(bool ActiveOnly = false) : IRequest<Result<List<BannerDto>>>;

public class GetBannersQueryHandler : IRequestHandler<GetBannersQuery, Result<List<BannerDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetBannersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<BannerDto>>> Handle(GetBannersQuery request, CancellationToken cancellationToken)
    {
        var banners = request.ActiveOnly
            ? await _unitOfWork.Banners.FindAsync(b => b.IsActive, cancellationToken)
            : await _unitOfWork.Banners.GetAllAsync(cancellationToken);

        var sorted = banners.OrderBy(b => b.SortOrder).ToList();
        var dtos = _mapper.Map<List<BannerDto>>(sorted);

        return Result.Success(dtos);
    }
}
