using KitTaoBao.Application.DTOs.Settings;

namespace KitTaoBao.Application.Interfaces;

public interface ISettingsService
{
    Task<T> GetAsync<T>(string key, T defaultValue, CancellationToken cancellationToken = default);

    Task<string> GetValueAsync(string key, string defaultValue, CancellationToken cancellationToken = default);

    Task<decimal> GetDepositPercentageAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetShippingFeeAsync(decimal totalWeightKg, CancellationToken cancellationToken = default);

    Task<List<SystemSettingDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task SetAsync(string key, string value, CancellationToken cancellationToken = default);
}
