using AutoMapper;
using KitTaoBao.Application.DTOs.Settings;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Settings.Queries;

public record GetSeoSettingsQuery : IRequest<Result<List<SeoSettingDto>>>;

public class GetSeoSettingsQueryHandler : IRequestHandler<GetSeoSettingsQuery, Result<List<SeoSettingDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetSeoSettingsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<SeoSettingDto>>> Handle(GetSeoSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await _unitOfWork.SeoSettings.GetAllAsync(cancellationToken);
        var dtos = _mapper.Map<List<SeoSettingDto>>(settings.OrderBy(s => s.PageKey).ToList());
        return Result.Success(dtos);
    }
}
