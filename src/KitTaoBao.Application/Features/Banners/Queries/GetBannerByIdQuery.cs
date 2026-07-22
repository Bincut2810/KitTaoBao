using AutoMapper;
using FluentValidation;
using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Banners.Queries;

public record GetBannerByIdQuery(Guid Id) : IRequest<Result<BannerDto>>;

public class GetBannerByIdQueryValidator : AbstractValidator<GetBannerByIdQuery>
{
    public GetBannerByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class GetBannerByIdQueryHandler : IRequestHandler<GetBannerByIdQuery, Result<BannerDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetBannerByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<BannerDto>> Handle(GetBannerByIdQuery request, CancellationToken cancellationToken)
    {
        var banner = await _unitOfWork.Banners.GetByIdAsync(request.Id, cancellationToken);
        if (banner is null)
        {
            return Result.Failure<BannerDto>("Không tìm thấy banner.");
        }

        return Result.Success(_mapper.Map<BannerDto>(banner));
    }
}
