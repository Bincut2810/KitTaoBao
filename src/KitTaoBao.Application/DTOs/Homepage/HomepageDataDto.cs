using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Application.DTOs.Products;

namespace KitTaoBao.Application.DTOs.Homepage;

public class HomepageDataDto
{
    public List<BannerDto> Banners { get; set; } = new();
    public List<ProductListDto> FeaturedProducts { get; set; } = new();
    public List<HomepageSectionDto> Sections { get; set; } = new();
    public string? Announcement { get; set; }
}
