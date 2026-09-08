using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af ISettingService.
/// Håndterer CRUD for systemkonfiguration.
/// </summary>
public class SettingService : ISettingService
{
    private readonly ISettingRepository _settingRepository;

    public SettingService(ISettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }

    public async Task<string?> GetValueAsync(string key)
    {
        var setting = await _settingRepository.GetByKeyAsync(key);
        return setting?.Value;
    }

    public async Task SetValueAsync(string key, string value)
        => await _settingRepository.UpdateByKeyAsync(key, value);

    public async Task<IEnumerable<Setting>> GetAllAsync()
        => await _settingRepository.GetAllAsync();
}