using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using KitTaoBao.Application.DTOs.Cart;
using KitTaoBao.Application.DTOs.Settings;
using KitTaoBao.Application.Interfaces;
using KitTaoBao.Domain.Constants;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;
using KitTaoBao.Domain.Interfaces.Repositories;
using KitTaoBao.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace KitTaoBao.Infrastructure.Services;

public class CloudinaryService : ICloudinaryService
{
    private readonly Cloudinary? _cloudinary;
    private readonly string _defaultFolder;
    private readonly bool _isConfigured;

    public bool IsConfigured => _isConfigured;

    public CloudinaryService(IOptions<CloudinarySettings> options)
    {
        var settings = options.Value;
        _defaultFolder = string.IsNullOrWhiteSpace(settings.Folder) ? "kittaobao" : settings.Folder;
        _isConfigured = !string.IsNullOrWhiteSpace(settings.CloudName)
            && !string.IsNullOrWhiteSpace(settings.ApiKey)
            && !string.IsNullOrWhiteSpace(settings.ApiSecret);

        if (_isConfigured)
        {
            _cloudinary = new Cloudinary(new Account(settings.CloudName, settings.ApiKey, settings.ApiSecret));
            _cloudinary.Api.Secure = true;
        }
    }

    public async Task<bool> PingAsync(CancellationToken cancellationToken = default)
    {
        if (!_isConfigured || _cloudinary is null)
        {
            return false;
        }

        var result = await _cloudinary.ListResourcesAsync(new ListResourcesParams
        {
            MaxResults = 1,
            Type = "upload"
        });
        return result.Error is null;
    }

    public async Task<Application.Interfaces.UploadResult> UploadImageAsync(
        Stream fileStream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default)
    {
        if (!_isConfigured || _cloudinary is null)
        {
            throw new InvalidOperationException(
                "Cloudinary chưa được cấu hình. Vui lòng thiết lập CLOUDINARY_CLOUD_NAME, CLOUDINARY_API_KEY và CLOUDINARY_API_SECRET.");
        }

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(fileName, fileStream),
            Folder = string.IsNullOrWhiteSpace(folder) ? _defaultFolder : folder,
            UseFilename = true,
            UniqueFilename = true,
            Overwrite = false
        };

        var result = await _cloudinary.UploadAsync(uploadParams, cancellationToken);
        if (result.Error is not null || result.SecureUrl is null)
        {
            throw new InvalidOperationException(result.Error?.Message ?? "Upload ảnh lên Cloudinary thất bại.");
        }

        return new Application.Interfaces.UploadResult
        {
            Url = result.SecureUrl.ToString(),
            PublicId = result.PublicId
        };
    }

    public async Task DeleteImageAsync(string publicId, CancellationToken cancellationToken = default)
    {
        if (!_isConfigured || _cloudinary is null || string.IsNullOrWhiteSpace(publicId))
        {
            return;
        }

        await _cloudinary.DestroyAsync(new DeletionParams(publicId));
    }
}

public class VietQrService : IVietQrService
{
    private readonly VietQrSettings _settings;

    public VietQrService(IOptions<VietQrSettings> options) => _settings = options.Value;

    public string GenerateQrUrl(
        decimal amount,
        string transferContent,
        string? bankBin = "970407",
        string? accountNo = AppConstants.BankAccountNumber,
        string? accountName = AppConstants.BankAccountName)
    {
        var bin = string.IsNullOrWhiteSpace(bankBin)
            ? (string.IsNullOrWhiteSpace(_settings.BankId) ? "970407" : _settings.BankId)
            : bankBin;
        var account = string.IsNullOrWhiteSpace(accountNo)
            ? (string.IsNullOrWhiteSpace(_settings.AccountNo) ? AppConstants.BankAccountNumber : _settings.AccountNo)
            : accountNo;
        var name = string.IsNullOrWhiteSpace(accountName)
            ? (string.IsNullOrWhiteSpace(_settings.AccountName) ? AppConstants.BankAccountName : _settings.AccountName)
            : accountName;
        var template = string.IsNullOrWhiteSpace(_settings.Template) ? "compact2" : _settings.Template;
        var amountInt = (long)Math.Round(amount, 0, MidpointRounding.AwayFromZero);

        return $"https://img.vietqr.io/image/{bin}-{account}-{template}.png?amount={amountInt}&addInfo={Uri.EscapeDataString(transferContent)}&accountName={Uri.EscapeDataString(name)}";
    }
}

public class CacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly ConcurrentDictionary<string, byte> _keys = new();

    public CacheService(IMemoryCache cache) => _cache = cache;

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        _cache.TryGetValue(key, out T? value);
        return Task.FromResult(value);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
        };
        options.RegisterPostEvictionCallback((k, _, _, _) =>
        {
            if (k is string s) _keys.TryRemove(s, out _);
        });
        _cache.Set(key, value, options);
        _keys.TryAdd(key, 0);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        _cache.Remove(key);
        _keys.TryRemove(key, out _);
        return Task.CompletedTask;
    }

    public Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        foreach (var key in _keys.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToList())
        {
            _cache.Remove(key);
            _keys.TryRemove(key, out _);
        }

        return Task.CompletedTask;
    }
}

public class CurrentAdminService : ICurrentAdminService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentAdminService(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

    private System.Security.Claims.ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public Guid? UserId
    {
        get
        {
            var value = User?.FindFirst(AppConstants.ClaimTypes.AdminUserId)?.Value
                ?? User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public string? Email =>
        User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
        ?? User?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;

    public string? FullName => User?.FindFirst(AppConstants.ClaimTypes.FullName)?.Value;

    public string? IpAddress => _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? UserAgent => _httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString();
}

public class AuditService : IAuditService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentAdminService _currentAdmin;

    public AuditService(IUnitOfWork unitOfWork, ICurrentAdminService currentAdmin)
    {
        _unitOfWork = unitOfWork;
        _currentAdmin = currentAdmin;
    }

    public async Task LogAsync(
        AuditAction action,
        string entityType,
        Guid? entityId,
        string? oldValues = null,
        string? newValues = null,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.AuditLogs.AddAsync(new AuditLog
        {
            AdminUserId = _currentAdmin.UserId,
            AdminEmail = _currentAdmin.Email ?? "system",
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            OldValues = oldValues,
            NewValues = newValues,
            IpAddress = _currentAdmin.IpAddress,
            UserAgent = _currentAdmin.UserAgent
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public class SlugService : ISlugService
{
    private readonly IUnitOfWork _unitOfWork;

    public SlugService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public string GenerateSlug(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return $"item-{Guid.NewGuid():N}"[..16];
        }

        var normalized = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(c is 'đ' or 'Đ' ? 'd' : c);
        }

        var slug = Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), @"[^a-z0-9\s-]", string.Empty);
        slug = Regex.Replace(slug, @"\s+", "-");
        slug = Regex.Replace(slug, @"-+", "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? $"item-{Guid.NewGuid():N}"[..16] : slug;
    }

    public async Task<string> EnsureUniqueProductSlugAsync(string baseSlug, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var root = GenerateSlug(baseSlug);
        var slug = root;
        var i = 1;
        while (await _unitOfWork.Products.ExistsAsync(p => p.Slug == slug && (!excludeId.HasValue || p.Id != excludeId.Value), cancellationToken))
        {
            slug = $"{root}-{i++}";
        }

        return slug;
    }

    public async Task<string> EnsureUniqueCategorySlugAsync(string baseSlug, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var root = GenerateSlug(baseSlug);
        var slug = root;
        var i = 1;
        while (await _unitOfWork.Categories.ExistsAsync(c => c.Slug == slug && (!excludeId.HasValue || c.Id != excludeId.Value), cancellationToken))
        {
            slug = $"{root}-{i++}";
        }

        return slug;
    }
}

public class SettingsService : ISettingsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public SettingsService(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<T> GetAsync<T>(string key, T defaultValue, CancellationToken cancellationToken = default)
    {
        var all = await GetDictionaryAsync(cancellationToken);
        if (!all.TryGetValue(key, out var raw) || string.IsNullOrWhiteSpace(raw))
        {
            return defaultValue;
        }

        try
        {
            return (T)Convert.ChangeType(raw, typeof(T), CultureInfo.InvariantCulture);
        }
        catch
        {
            return defaultValue;
        }
    }

    public Task<string> GetValueAsync(string key, string defaultValue, CancellationToken cancellationToken = default) =>
        GetAsync(key, defaultValue, cancellationToken);

    public Task<decimal> GetDepositPercentageAsync(CancellationToken cancellationToken = default) =>
        GetAsync(AppConstants.SystemSettingKeys.DepositPercentage, AppConstants.DefaultDepositPercentage, cancellationToken);

    public async Task<decimal> GetShippingFeeAsync(decimal totalWeightKg, CancellationToken cancellationToken = default)
    {
        var perKg = await GetAsync(AppConstants.SystemSettingKeys.ShippingFeePerKg, 35000m, cancellationToken);
        var weight = totalWeightKg <= 0 ? 0.1m : totalWeightKg;
        return Math.Round(perKg * weight, 0, MidpointRounding.AwayFromZero);
    }

    public async Task<List<SystemSettingDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _unitOfWork.SystemSettings.GetAllAsync(cancellationToken);
        return settings
            .OrderBy(x => x.Group)
            .ThenBy(x => x.Key)
            .Select(x => new SystemSettingDto
            {
                Id = x.Id,
                Key = x.Key,
                Value = x.Value,
                Group = x.Group,
                Description = x.Description
            })
            .ToList();
    }

    public async Task SetAsync(string key, string value, CancellationToken cancellationToken = default)
    {
        var existing = (await _unitOfWork.SystemSettings.FindAsync(x => x.Key == key, cancellationToken)).FirstOrDefault();
        if (existing is null)
        {
            await _unitOfWork.SystemSettings.AddAsync(new SystemSetting { Key = key, Value = value }, cancellationToken);
        }
        else
        {
            var entity = await _unitOfWork.SystemSettings.GetByIdAsync(existing.Id, cancellationToken);
            if (entity is not null)
            {
                entity.Value = value;
                _unitOfWork.SystemSettings.Update(entity);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _cacheService.RemoveAsync(AppConstants.CacheKeys.SystemSettings, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, string>> GetDictionaryAsync(CancellationToken cancellationToken)
    {
        var cached = await _cacheService.GetAsync<Dictionary<string, string>>(AppConstants.CacheKeys.SystemSettings, cancellationToken);
        if (cached is not null) return cached;

        var settings = await _unitOfWork.SystemSettings.GetAllAsync(cancellationToken);
        var dict = settings.ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);
        await _cacheService.SetAsync(AppConstants.CacheKeys.SystemSettings, dict, TimeSpan.FromMinutes(30), cancellationToken);
        return dict;
    }
}

public class CartService : ICartService
{
    private const string CartSessionKey = "kittaobao.cart";
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
    {
        _httpContextAccessor = httpContextAccessor;
        _unitOfWork = unitOfWork;
    }

    private ISession Session =>
        _httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Session is not available.");

    public Task<CartDto> GetCartAsync(CancellationToken cancellationToken = default) => Task.FromResult(LoadCart());

    public async Task<CartDto> AddItemAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        if (quantity < 1) quantity = 1;
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken);
        if (product is null || product.Status != ProductStatus.Active)
        {
            throw new InvalidOperationException("Sản phẩm không khả dụng.");
        }

        var cart = LoadCart();
        var existing = cart.Items.FirstOrDefault(x => x.ProductId == productId);
        if (existing is not null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            var image = product.Images.OrderByDescending(i => i.IsPrimary).ThenBy(i => i.SortOrder).FirstOrDefault();
            cart.Items.Add(new CartItemDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductChineseName = product.ChineseName,
                ProductSlug = product.Slug,
                ImageUrl = image?.Url,
                Price = product.Price,
                Weight = product.Weight,
                Quantity = quantity
            });
        }

        SaveCart(cart);
        return cart;
    }

    public Task<CartDto> UpdateQuantityAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        var cart = LoadCart();
        var item = cart.Items.FirstOrDefault(x => x.ProductId == productId);
        if (item is not null)
        {
            if (quantity <= 0) cart.Items.Remove(item);
            else item.Quantity = quantity;
            SaveCart(cart);
        }

        return Task.FromResult(cart);
    }

    public Task<CartDto> RemoveItemAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var cart = LoadCart();
        cart.Items.RemoveAll(x => x.ProductId == productId);
        SaveCart(cart);
        return Task.FromResult(cart);
    }

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        Session.Remove(CartSessionKey);
        return Task.CompletedTask;
    }

    private CartDto LoadCart()
    {
        var json = Session.GetString(CartSessionKey);
        return string.IsNullOrWhiteSpace(json)
            ? new CartDto()
            : JsonSerializer.Deserialize<CartDto>(json) ?? new CartDto();
    }

    private void SaveCart(CartDto cart) =>
        Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
}

public class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<AdminUser> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(new AdminUser(), password);

    public bool Verify(string password, string passwordHash)
    {
        var result = _hasher.VerifyHashedPassword(new AdminUser(), passwordHash, password);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
