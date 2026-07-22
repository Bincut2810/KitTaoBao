using AutoMapper;
using KitTaoBao.Application.DTOs.Admin;
using KitTaoBao.Application.DTOs.Audit;
using KitTaoBao.Application.DTOs.Banner;
using KitTaoBao.Application.DTOs.Categories;
using KitTaoBao.Application.DTOs.Contact;
using KitTaoBao.Application.DTOs.Customers;
using KitTaoBao.Application.DTOs.Faq;
using KitTaoBao.Application.DTOs.Homepage;
using KitTaoBao.Application.DTOs.Orders;
using KitTaoBao.Application.DTOs.Payments;
using KitTaoBao.Application.DTOs.Products;
using KitTaoBao.Application.DTOs.Settings;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductListDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
            .ForMember(d => d.PrimaryImageUrl, o => o.MapFrom(s =>
                s.Images
                    .OrderByDescending(i => i.IsPrimary)
                    .ThenBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault()));

        CreateMap<Product, ProductDetailDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
            .ForMember(d => d.CategorySlug, o => o.MapFrom(s => s.Category != null ? s.Category.Slug : string.Empty));

        CreateMap<ProductImage, ProductImageDto>();

        CreateMap<Category, CategoryListDto>()
            .ForMember(d => d.ProductCount, o => o.Ignore());

        CreateMap<Category, CategoryDto>()
            .ForMember(d => d.ParentName, o => o.MapFrom(s => s.Parent != null ? s.Parent.Name : null))
            .ForMember(d => d.ProductCount, o => o.Ignore());

        CreateMap<Order, OrderListDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.FullName : string.Empty))
            .ForMember(d => d.CustomerPhone, o => o.MapFrom(s => s.Customer != null ? s.Customer.PhoneNumber : string.Empty))
            .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.Items.Count));

        CreateMap<Order, OrderDetailDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.FullName : string.Empty))
            .ForMember(d => d.CustomerPhone, o => o.MapFrom(s => s.Customer != null ? s.Customer.PhoneNumber : string.Empty))
            .ForMember(d => d.CustomerEmail, o => o.MapFrom(s => s.Customer != null ? s.Customer.Email : null))
            .ForMember(d => d.Province, o => o.MapFrom(s => s.Customer != null ? s.Customer.Province : string.Empty))
            .ForMember(d => d.District, o => o.MapFrom(s => s.Customer != null ? s.Customer.District : string.Empty))
            .ForMember(d => d.Ward, o => o.MapFrom(s => s.Customer != null ? s.Customer.Ward : string.Empty))
            .ForMember(d => d.DetailedAddress, o => o.MapFrom(s => s.Customer != null ? s.Customer.DetailedAddress : string.Empty));

        CreateMap<Order, TrackOrderResultDto>().IncludeBase<Order, OrderDetailDto>();

        CreateMap<Order, RecentOrderDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.FullName : string.Empty));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.LineTotal, o => o.MapFrom(s => s.UnitPrice * s.Quantity));

        CreateMap<OrderStatusHistory, OrderStatusHistoryDto>();

        CreateMap<Payment, PaymentDto>()
            .ForMember(d => d.OrderNumber, o => o.MapFrom(s => s.Order != null ? s.Order.OrderNumber : null));

        CreateMap<Customer, CustomerDto>()
            .ForMember(d => d.OrderCount, o => o.MapFrom(s => s.Orders.Count))
            .ForMember(d => d.TotalSpent, o => o.MapFrom(s =>
                s.Orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.DepositAmount)));

        CreateMap<Customer, CustomerDetailDto>()
            .IncludeBase<Customer, CustomerDto>()
            .ForMember(d => d.Orders, o => o.Ignore());

        CreateMap<Faq, FaqDto>();
        CreateMap<HomepageBanner, BannerDto>();
        CreateMap<HomepageSection, HomepageSectionDto>();
        CreateMap<SystemSetting, SystemSettingDto>();
        CreateMap<SeoSetting, SeoSettingDto>();
        CreateMap<ContactMessage, ContactMessageDto>();
        CreateMap<AuditLog, AuditLogDto>();
    }
}
