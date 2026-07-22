using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Interfaces.Repositories;
using KitTaoBao.Infrastructure.Options;
using KitTaoBao.Infrastructure.Persistence;
using KitTaoBao.Infrastructure.Persistence.Interceptors;
using KitTaoBao.Infrastructure.Persistence.Repositories;
using KitTaoBao.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KitTaoBao.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CloudinarySettings>(configuration.GetSection(CloudinarySettings.SectionName));
        services.Configure<VietQrSettings>(configuration.GetSection(VietQrSettings.SectionName));
        services.Configure<BankSettings>(configuration.GetSection(BankSettings.SectionName));
        services.Configure<AppSettings>(configuration.GetSection(AppSettings.SectionName));
        services.Configure<AnalyticsSettings>(configuration.GetSection(AnalyticsSettings.SectionName));

        services.AddSingleton<AuditableEntityInterceptor>();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. " +
                "Set ConnectionStrings__DefaultConnection (Neon/PostgreSQL) via environment variables.");
        }

        connectionString = PostgresConnectionString.EnsureProductionCompatibility(connectionString, configuration);

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseNpgsql(
                connectionString,
                npgsql =>
                {
                    npgsql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    npgsql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null);
                    npgsql.CommandTimeout(30);
                });
            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddMemoryCache();
        services.AddHttpContextAccessor();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<ICloudinaryService, CloudinaryService>();
        services.AddScoped<IVietQrService, VietQrService>();
        services.AddSingleton<ICacheService, CacheService>();
        services.AddScoped<ICurrentAdminService, CurrentAdminService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<ISlugService, SlugService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<ICartService, CartService>();
        services.AddSingleton<IPasswordHasher, PasswordHasherService>();

        return services;
    }
}
