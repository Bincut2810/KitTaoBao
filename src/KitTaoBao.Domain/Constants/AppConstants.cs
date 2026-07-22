namespace KitTaoBao.Domain.Constants;

public static class AppConstants
{
    public const decimal DefaultDepositPercentage = 50m;
    public const int PaymentTimeoutMinutes = 15;
    public const string OrderNumberPrefix = "KITTB";

    public const string DefaultAdminEmail = "admin@kittaobao.com";
    public const string DefaultAdminFullName = "KitTaoBao Admin";
    public const string DefaultAdminPassword = "Admin@123456";

    public const string BankName = "Techcombank";
    public const string BankAccountNumber = "1116012007";
    public const string BankAccountName = "A Lang Duc Manh";
    public const string BankShortName = "TCB";

    public const string CurrencyCode = "VND";
    public const string DefaultLocale = "vi-VN";
    public const string DefaultTimeZone = "SE Asia Standard Time";

    public static class CacheKeys
    {
        public const string Categories = "cache:categories";
        public const string FeaturedProducts = "cache:featured-products";
        public const string HomepageBanners = "cache:homepage-banners";
        public const string HomepageSections = "cache:homepage-sections";
        public const string Faqs = "cache:faqs";
        public const string SystemSettings = "cache:system-settings";
        public const string SeoSettings = "cache:seo-settings";
        public const string ProductBySlug = "cache:product:slug:";
        public const string CategoryBySlug = "cache:category:slug:";
    }

    public static class SystemSettingKeys
    {
        public const string DepositPercentage = "order.deposit-percentage";
        public const string PaymentTimeoutMinutes = "order.payment-timeout-minutes";
        public const string ShippingFeePerKg = "order.shipping-fee-per-kg";
        public const string ContactEmail = "contact.email";
        public const string ContactPhone = "contact.phone";
        public const string SiteName = "site.name";
        public const string SiteDescription = "site.description";
        public const string SiteAnnouncement = "site.announcement";
        public const string MaintenanceMode = "site.maintenance_mode";
    }

    public static class SeoPageKeys
    {
        public const string Home = "home";
        public const string Products = "products";
        public const string ProductDetail = "product-detail";
        public const string About = "about";
        public const string Contact = "contact";
        public const string Faq = "faq";
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string SuperAdmin = "SuperAdmin";
    }

    public static class ClaimTypes
    {
        public const string AdminUserId = "admin_user_id";
        public const string FullName = "full_name";
    }

    public static class Pagination
    {
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 100;
    }

    public static string BuildOrderNumber(long sequence) =>
        $"{DateTime.UtcNow:yyyyMMdd}{sequence:D6}";

    public static string BuildTransferContent(string orderNumber) =>
        $"{OrderNumberPrefix}-{orderNumber}";
}
