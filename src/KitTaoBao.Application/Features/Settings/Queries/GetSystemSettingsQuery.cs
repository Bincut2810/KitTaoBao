using AutoMapper;
using KitTaoBao.Application.DTOs.Settings;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Settings.Queries;

public record GetSystemSettingsQuery : IRequest<Result<List<SystemSettingDto>>>;

public class GetSystemSettingsQueryHandler : IRequestHandler<GetSystemSettingsQuery, Result<List<SystemSettingDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetSystemSettingsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<SystemSettingDto>>> Handle(
        GetSystemSettingsQuery request,
        CancellationToken cancellationToken)
    {
        var settings = await _unitOfWork.SystemSettings.GetAllAsync(cancellationToken);
        var ordered = settings.OrderBy(s => s.Group).ThenBy(s => s.Key).ToList();
        var dtos = _mapper.Map<List<SystemSettingDto>>(ordered);
        return Result.Success(dtos);
    }
}
