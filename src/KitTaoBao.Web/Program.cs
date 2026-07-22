using System.Threading.RateLimiting;
using AspNetCoreRateLimit;
using KitTaoBao.Application;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Infrastructure;
using KitTaoBao.Infrastructure.Logging;
using KitTaoBao.Infrastructure.Options;
using KitTaoBao.Infrastructure.Persistence;
using KitTaoBao.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseKitTaoBaoSerilog();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var forceHttps = builder.Configuration.GetValue("App:ForceHttps", builder.Environment.IsProduction());
var cookieSecurePolicy = forceHttps ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;

builder.Services
    .AddAuthentication("AdminCookies")
    .AddCookie("AdminCookies", options =>
    {
        options.LoginPath = "/admin/login";
        options.LogoutPath = "/admin/logout";
        options.AccessDeniedPath = "/admin/login";
        options.Cookie.Name = "kittaobao.admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.AddAuthenticationSchemes("AdminCookies").RequireAuthenticatedUser());
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder("Admin", "/", "AdminOnly");
    options.Conventions.AllowAnonymousToAreaPage("Admin", "/Login");
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "kittaobao.session";
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "kittaobao.csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
});

builder.Services.AddHttpContextAccessor();

var dataProtectionPath = Path.Combine(builder.Environment.ContentRootPath, "dataprotection-keys");
Directory.CreateDirectory(dataProtectionPath);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath))
    .SetApplicationName("KitTaoBao");

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});

builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.Configure<IpRateLimitPolicies>(builder.Configuration.GetSection("IpRateLimitPolicies"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is missing. Set ConnectionStrings__DefaultConnection.");
}

var healthConnectionString = PostgresConnectionString.EnsureProductionCompatibility(
    connectionString,
    builder.Configuration);

builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live" })
    .AddNpgSql(healthConnectionString, name: "postgresql", tags: new[] { "db", "ready" })
    .AddCheck("cloudinary-config", () =>
    {
        var cloudName = builder.Configuration["Cloudinary:CloudName"];
        var apiKey = builder.Configuration["Cloudinary:ApiKey"];
        var apiSecret = builder.Configuration["Cloudinary:ApiSecret"];
        var configured = !string.IsNullOrWhiteSpace(cloudName)
            && !string.IsNullOrWhiteSpace(apiKey)
            && !string.IsNullOrWhiteSpace(apiSecret);
        return configured
            ? HealthCheckResult.Healthy("Cloudinary credentials present")
            : HealthCheckResult.Degraded("Cloudinary credentials missing");
    }, tags: new[] { "ready", "cloudinary" });

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    // When behind a known reverse proxy, set KnownProxies/Networks via config.
    // Clearing both is convenient for Docker/nginx but must not expose the app port publicly.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

var appSettings = app.Services.GetRequiredService<IOptions<AppSettings>>().Value;

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    if (appSettings.ForceHttps)
    {
        app.UseHsts();
    }
}

app.UseStatusCodePagesWithReExecute("/StatusCode/{0}");

if (appSettings.ForceHttps)
{
    app.UseHttpsRedirection();
}

app.UseResponseCompression();

app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["X-XSS-Protection"] = "0";
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
    headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "img-src 'self' https: data: blob:; " +
        "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
        "font-src 'self' https://fonts.gstatic.com; " +
        "script-src 'self' 'unsafe-inline' https://www.googletagmanager.com https://connect.facebook.net; " +
        "connect-src 'self' https://www.google-analytics.com https://www.facebook.com; " +
        "frame-ancestors 'none';";
    await next();
});

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        var oneWeek = TimeSpan.FromDays(7).TotalSeconds;
        ctx.Context.Response.Headers["Cache-Control"] = $"public,max-age={oneWeek}";
    }
});

app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? string.Empty;
    var isExempt = path.StartsWith("/admin", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/health", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/css", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/js", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/images", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/maintenance", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/robots.txt", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/sitemap.xml", StringComparison.OrdinalIgnoreCase);

    if (!isExempt)
    {
        var settingsService = context.RequestServices.GetRequiredService<ISettingsService>();
        var maintenanceOn = await settingsService.GetAsync(
            KitTaoBao.Domain.Constants.AppConstants.SystemSettingKeys.MaintenanceMode,
            false,
            context.RequestAborted);
        if (maintenanceOn)
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Request.Path = "/maintenance";
        }
    }

    await next();
});

app.UseRouting();
app.UseIpRateLimiting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

// /health stays lightweight for Render/Docker probes (liveness only).
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});

app.MapGet("/robots.txt", (HttpContext context) =>
{
    var baseUrl = appSettings.BaseUrl.TrimEnd('/');
    var content =
        "User-agent: *\n" +
        "Allow: /\n" +
        "Disallow: /admin\n" +
        "Disallow: /cart\n" +
        "Disallow: /checkout\n" +
        $"\nSitemap: {baseUrl}/sitemap.xml\n";
    return Results.Text(content, "text/plain");
});

app.MapGet("/sitemap.xml", async (HttpContext context, KitTaoBao.Domain.Interfaces.Repositories.IUnitOfWork unitOfWork) =>
{
    var baseUrl = appSettings.BaseUrl.TrimEnd('/');
    var staticUrls = new[] { "", "/products", "/categories", "/faq", "/contact", "/about", "/track", "/terms", "/privacy" };

    var products = await unitOfWork.Products.GetAllAsync(context.RequestAborted);
    var categories = await unitOfWork.Categories.GetAllAsync(context.RequestAborted);

    var sb = new System.Text.StringBuilder();
    sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
    sb.Append("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");

    foreach (var url in staticUrls)
    {
        sb.Append("<url><loc>").Append(baseUrl).Append(url).Append("</loc><changefreq>weekly</changefreq></url>");
    }

    foreach (var product in products.Where(p => p.Status == KitTaoBao.Domain.Enums.ProductStatus.Active))
    {
        sb.Append("<url><loc>").Append(baseUrl).Append("/products/").Append(product.Slug)
            .Append("</loc><lastmod>").Append(product.UpdatedAt.ToString("yyyy-MM-dd")).Append("</lastmod></url>");
    }

    foreach (var category in categories.Where(c => c.IsActive))
    {
        sb.Append("<url><loc>").Append(baseUrl).Append("/categories/").Append(category.Slug).Append("</loc></url>");
    }

    sb.Append("</urlset>");

    return Results.Content(sb.ToString(), "application/xml");
});

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        await DbSeeder.SeedAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex, "Database migrate/seed failed.");
        if (app.Environment.IsProduction())
        {
            throw;
        }

        logger.LogWarning("Continuing startup in non-Production environment despite seed failure.");
    }
}

app.Run();
