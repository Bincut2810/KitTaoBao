using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KitTaoBao.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var environment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();

        await context.Database.MigrateAsync();

        if (!await context.AdminUsers.IgnoreQueryFilters().AnyAsync())
        {
            var adminPassword = configuration["Admin:Password"];
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                if (environment.IsProduction())
                {
                    throw new InvalidOperationException(
                        "ADMIN_PASSWORD / Admin__Password must be set before first Production seed.");
                }

                adminPassword = AppConstants.DefaultAdminPassword;
                logger.LogWarning(
                    "Seeding admin with development default password. Set Admin__Password before production deploy.");
            }

            context.AdminUsers.Add(new AdminUser
            {
                Email = AppConstants.DefaultAdminEmail,
                FullName = AppConstants.DefaultAdminFullName,
                PasswordHash = passwordHasher.Hash(adminPassword),
                IsActive = true
            });
            logger.LogInformation("Seeded default admin user {Email}", AppConstants.DefaultAdminEmail);
        }

        if (!await context.Categories.IgnoreQueryFilters().AnyAsync())
        {
            var categories = new[]
            {
                new Category { Name = "Thời trang", Slug = "thoi-trang", Description = "Quần áo, giày dép order Taobao", SortOrder = 1, IsActive = true },
                new Category { Name = "Đồ điện tử", Slug = "do-dien-tu", Description = "Phụ kiện công nghệ, gadget", SortOrder = 2, IsActive = true },
                new Category { Name = "Mỹ phẩm", Slug = "my-pham", Description = "Skincare, makeup nội địa Trung", SortOrder = 3, IsActive = true },
                new Category { Name = "Phụ kiện", Slug = "phu-kien", Description = "Túi, ví, trang sức", SortOrder = 4, IsActive = true },
                new Category { Name = "Gia dụng", Slug = "gia-dung", Description = "Đồ dùng nhà bếp, trang trí", SortOrder = 5, IsActive = true }
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} categories", categories.Length);
        }

        if (!await context.Products.IgnoreQueryFilters().AnyAsync())
        {
            var cats = await context.Categories.ToListAsync();
            Category Cat(string slug) => cats.First(c => c.Slug == slug);

            var products = new List<Product>
            {
                CreateProduct("Áo khoác denim classic", "经典牛仔外套", "ao-khoac-denim-classic", 450000, 0.6m, Cat("thoi-trang"), true, "7-12 ngày"),
                CreateProduct("Giày sneaker trắng tối giản", "简约小白鞋", "giay-sneaker-trang", 680000, 0.9m, Cat("thoi-trang"), true, "10-15 ngày"),
                CreateProduct("Tai nghe Bluetooth Pro", "蓝牙耳机Pro", "tai-nghe-bluetooth-pro", 320000, 0.25m, Cat("do-dien-tu"), true, "7-10 ngày"),
                CreateProduct("Ốp lưng MagSafe trong suốt", "MagSafe透明壳", "op-lung-magsafe", 120000, 0.1m, Cat("do-dien-tu"), false, "5-10 ngày"),
                CreateProduct("Serum Vitamin C 30ml", "维C精华30ml", "serum-vitamin-c", 280000, 0.15m, Cat("my-pham"), true, "7-12 ngày"),
                CreateProduct("Son tint lâu trôi", "持久唇釉", "son-tint-lau-troi", 165000, 0.08m, Cat("my-pham"), false, "7-12 ngày"),
                CreateProduct("Túi tote canvas premium", "帆布托特包", "tui-tote-canvas", 390000, 0.45m, Cat("phu-kien"), true, "8-14 ngày"),
                CreateProduct("Kính mát acetate", "醋酸太阳镜", "kinh-mat-acetate", 410000, 0.2m, Cat("phu-kien"), false, "8-14 ngày"),
                CreateProduct("Bình giữ nhiệt 500ml", "保温瓶500ml", "binh-giu-nhiet-500", 210000, 0.55m, Cat("gia-dung"), true, "10-15 ngày"),
                CreateProduct("Đèn bàn LED cảm ứng", "触控LED台灯", "den-ban-led", 350000, 0.8m, Cat("gia-dung"), false, "10-15 ngày"),
                CreateProduct("Áo thun cotton oversize", "纯棉宽松T恤", "ao-thun-cotton-oversize", 189000, 0.3m, Cat("thoi-trang"), true, "7-12 ngày"),
                CreateProduct("Máy xay cầm tay mini", "迷你手持搅拌机", "may-xay-cam-tay", 275000, 0.7m, Cat("gia-dung"), false, "10-16 ngày")
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} products", products.Count);
        }

        if (!await context.Faqs.IgnoreQueryFilters().AnyAsync())
        {
            context.Faqs.AddRange(
                new Faq
                {
                    Question = "KitTaoBao hoạt động như thế nào?",
                    Answer = "Bạn chọn sản phẩm, đặt cọc 50%, chúng tôi mua hàng trên Taobao và vận chuyển về Việt Nam. Bạn không cần tài khoản Taobao.",
                    SortOrder = 1,
                    IsActive = true
                },
                new Faq
                {
                    Question = "Tại sao phải đặt cọc 50%?",
                    Answer = "Tiền cọc dùng để KitTaoBao thanh toán đơn hàng Taobao và các chi phí phát sinh ban đầu. Phần còn lại thanh toán khi hàng về Việt Nam.",
                    SortOrder = 2,
                    IsActive = true
                },
                new Faq
                {
                    Question = "Thời gian nhận hàng bao lâu?",
                    Answer = "Thông thường 7–15 ngày tùy sản phẩm và tuyến vận chuyển quốc tế. Mỗi sản phẩm có ước tính riêng trên trang chi tiết.",
                    SortOrder = 3,
                    IsActive = true
                },
                new Faq
                {
                    Question = "Làm sao để theo dõi đơn hàng?",
                    Answer = "Vào trang Tra cứu đơn, nhập mã đơn và số điện thoại đã dùng khi đặt hàng. Không cần đăng nhập.",
                    SortOrder = 4,
                    IsActive = true
                },
                new Faq
                {
                    Question = "Thanh toán bằng cách nào?",
                    Answer = "Chuyển khoản Techcombank theo VietQR trên trang thanh toán, nội dung chuyển khoản đúng định dạng KITTB-{MãĐơn}.",
                    SortOrder = 5,
                    IsActive = true
                },
                new Faq
                {
                    Question = "Tôi có thể hủy đơn không?",
                    Answer = "Đơn ở trạng thái Chờ thanh toán có thể hết hạn sau 15 phút. Sau khi admin xác nhận thanh toán, vui lòng liên hệ hỗ trợ để được tư vấn.",
                    SortOrder = 6,
                    IsActive = true
                });
        }

        if (!await context.SystemSettings.IgnoreQueryFilters().AnyAsync())
        {
            context.SystemSettings.AddRange(
                S("order.deposit-percentage", "50", "order", "Phần trăm đặt cọc"),
                S("order.payment-timeout-minutes", "15", "order", "Thời hạn thanh toán (phút)"),
                S("order.shipping-fee-per-kg", "35000", "order", "Phí ship / kg (VND)"),
                S("order.exchange-rate", "3600", "order", "Tỷ giá CNY/VND tham khảo"),
                S("site.name", "KitTaoBao", "site", "Tên website"),
                S("site.description", "Dịch vụ order Taobao cao cấp — tối giản, minh bạch, tận tâm.", "site", "Mô tả"),
                S("site.announcement", "Đặt cọc 50% · Giao hàng toàn quốc · Hỗ trợ Zalo 24/7", "site", "Thanh thông báo"),
                S("site.maintenance_mode", "false", "site", "Chế độ bảo trì"),
                S("contact.email", "hello@kittaobao.com", "contact", "Email liên hệ"),
                S("contact.phone", "0901234567", "contact", "Hotline"),
                S("contact.address", "Việt Nam", "contact", "Địa chỉ"),
                S("social.zalo", "https://zalo.me/0901234567", "social", "Zalo"),
                S("social.messenger", "https://m.me/kittaobao", "social", "Messenger"),
                S("social.facebook", "https://facebook.com/kittaobao", "social", "Facebook"),
                S("analytics.ga_id", "", "analytics", "Google Analytics ID"),
                S("analytics.fb_pixel", "", "analytics", "Facebook Pixel ID"));
        }

        if (!await context.SeoSettings.IgnoreQueryFilters().AnyAsync())
        {
            context.SeoSettings.AddRange(
                new SeoSetting { PageKey = "home", MetaTitle = "KitTaoBao — Order Taobao Cao Cấp", MetaDescription = "Dịch vụ mua hộ Taobao chuyên nghiệp. Đặt cọc 50%, theo dõi đơn dễ dàng, không cần tài khoản.", Keywords = "order taobao, mua hộ taobao, kittaobao" },
                new SeoSetting { PageKey = "products", MetaTitle = "Sản phẩm | KitTaoBao", MetaDescription = "Khám phá danh mục sản phẩm order từ Taobao.", Keywords = "sản phẩm taobao" },
                new SeoSetting { PageKey = "about", MetaTitle = "Về chúng tôi | KitTaoBao", MetaDescription = "KitTaoBao — nền tảng order Taobao premium.", Keywords = "về kittaobao" },
                new SeoSetting { PageKey = "contact", MetaTitle = "Liên hệ | KitTaoBao", MetaDescription = "Liên hệ đội ngũ KitTaoBao qua Zalo, Messenger hoặc form.", Keywords = "liên hệ" },
                new SeoSetting { PageKey = "faq", MetaTitle = "Câu hỏi thường gặp | KitTaoBao", MetaDescription = "Giải đáp về đặt cọc, vận chuyển và theo dõi đơn hàng.", Keywords = "faq order taobao" });
        }

        if (!await context.HomepageBanners.IgnoreQueryFilters().AnyAsync())
        {
            context.HomepageBanners.AddRange(
                new HomepageBanner
                {
                    Title = "Order Taobao đẳng cấp",
                    Subtitle = "Chọn hàng — đặt cọc 50% — chúng tôi lo phần còn lại",
                    ImageUrl = "https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=1600&q=80",
                    LinkUrl = "/products",
                    SortOrder = 1,
                    IsActive = true
                },
                new HomepageBanner
                {
                    Title = "Minh bạch từng bước",
                    Subtitle = "Theo dõi trạng thái đơn real-time bằng mã đơn & SĐT",
                    ImageUrl = "https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=1600&q=80",
                    LinkUrl = "/track",
                    SortOrder = 2,
                    IsActive = true
                });
        }

        if (!await context.HomepageSections.IgnoreQueryFilters().AnyAsync())
        {
            context.HomepageSections.AddRange(
                new HomepageSection
                {
                    Key = "how-it-works",
                    Title = "Quy trình 4 bước",
                    Content = "Chọn sản phẩm → Thanh toán cọc → KitTaoBao mua hàng Taobao → Nhận hàng tại Việt Nam",
                    SortOrder = 1,
                    IsActive = true,
                    IsVisible = true
                },
                new HomepageSection
                {
                    Key = "why-us",
                    Title = "Vì sao chọn KitTaoBao",
                    Content = "Không cần tài khoản · VietQR tức thì · Cập nhật trạng thái rõ ràng · Hỗ trợ tận tâm",
                    SortOrder = 2,
                    IsActive = true,
                    IsVisible = true
                });
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Database seed completed.");
    }

    private static SystemSetting S(string key, string value, string group, string description) =>
        new() { Key = key, Value = value, Group = group, Description = description };

    private static Product CreateProduct(
        string name,
        string chinese,
        string slug,
        decimal price,
        decimal weight,
        Category category,
        bool featured,
        string eta)
    {
        var product = new Product
        {
            Name = name,
            ChineseName = chinese,
            Slug = slug,
            Description = $"{name} — hàng order Taobao chính hãng qua KitTaoBao. Ước tính giao: {eta}.",
            Price = price,
            Weight = weight,
            CategoryId = category.Id,
            IsFeatured = featured,
            Status = ProductStatus.Active,
            EstimatedShippingTime = eta,
            TaobaoUrl = "https://world.taobao.com/"
        };

        product.Images.Add(new ProductImage
        {
            Url = $"https://picsum.photos/seed/{slug}/800/1000",
            SortOrder = 0,
            IsPrimary = true,
            Alt = name
        });

        return product;
    }
}
