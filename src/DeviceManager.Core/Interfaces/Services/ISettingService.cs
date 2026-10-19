using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for systemkonfiguration (settings CRUD).
/// </summary>
public interface ISettingService
{
    Task<string?> GetValueAsync(string key);
    Task SetValueAsync(string key, string value);
    Task<IEnumerable<Setting>> GetAllAsync();
    Task<Setting> UpsertAsync(string key, string value, string? description = null);
    Task DeleteAsync(string key);
}