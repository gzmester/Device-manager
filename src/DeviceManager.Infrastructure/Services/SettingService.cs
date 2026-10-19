using DeviceManager.Core.Entities;
using DeviceManager.Core.Exceptions;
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
    {
        // PUT-semantik: fejler hvis setting ikke findes (brug UpsertAsync til oprettelse)
        _ = await _settingRepository.GetByKeyAsync(key)
            ?? throw new NotFoundException(nameof(Setting), key);
        await _settingRepository.UpdateByKeyAsync(key, value);
    }

    public async Task<IEnumerable<Setting>> GetAllAsync()
        => await _settingRepository.GetAllAsync();

    public async Task<Setting> UpsertAsync(string key, string value, string? description = null)
    {
        var setting = await _settingRepository.GetByKeyAsync(key);
        if (setting is null)
        {
            setting = new Setting { Key = key, Value = value, Description = description };
            return await _settingRepository.AddAsync(setting);
        }

        setting.Value = value;
        if (description is not null) setting.Description = description;
        await _settingRepository.UpdateAsync(setting);
        return setting;
    }

    public async Task DeleteAsync(string key)
    {
        var setting = await _settingRepository.GetByKeyAsync(key)
            ?? throw new NotFoundException(nameof(Setting), key);
        await _settingRepository.DeleteAsync(setting.Id);
    }
}