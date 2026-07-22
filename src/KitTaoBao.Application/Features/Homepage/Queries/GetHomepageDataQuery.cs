using AutoMapper;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Interfaces.Repositories;
using MediatR;

namespace KitTaoBao.Application.Features.Homepage.Queries;

public record GetHomepageDataQuery : IRequest<Result<HomepageDataDto>>;

public class GetHomepageDataQueryHandler : IRequestHandler<GetHomepageDataQuery, Result<HomepageDataDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISettingsService _settingsService;
    private readonly IMapper _mapper;

    public GetHomepageDataQueryHandler(
        IUnitOfWork unitOfWork,
        ISettingsService settingsService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _settingsService = settingsService;
        _mapper = mapper;
    }

    public async Task<Result<HomepageDataDto>> Handle(GetHomepageDataQuery request, CancellationToken cancellationToken)
    {
        var banners = await _unitOfWork.Banners.FindAsync(b => b.IsActive, cancellationToken);
        var sections = await _unitOfWork.HomepageSections.FindAsync(s => s.IsVisible, cancellationToken);
        var featuredProducts = await _unitOfWork.Products.GetFeaturedAsync(8, cancellationToken);

        var announcement = await _settingsService.GetAsync(
            AppConstants.SystemSettingKeys.SiteAnnouncement,
            string.Empty,
            cancellationToken);

        var dto = new HomepageDataDto
        {
            Banners = _mapper.Map<List<Application.DTOs.Banner.BannerDto>>(
                banners.OrderBy(b => b.SortOrder).ToList()),
            FeaturedProducts = _mapper.Map<List<ProductListDto>>(featuredProducts),
            Sections = _mapper.Map<List<HomepageSectionDto>>(sections.OrderBy(s => s.SortOrder).ToList()),
            Announcement = string.IsNullOrWhiteSpace(announcement) ? null : announcement
        };

        return Result.Success(dto);
    }
}
