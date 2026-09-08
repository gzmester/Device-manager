using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Repository for systemkonfiguration (key/value).
/// </summary>
public interface ISettingRepository : IRepository<Setting>
{
    Task<Setting?> GetByKeyAsync(string key);
    Task UpdateByKeyAsync(string key, string value);
}