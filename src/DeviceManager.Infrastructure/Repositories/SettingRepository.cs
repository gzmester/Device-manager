using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Repositories;

/// <summary>
/// Repository for systemkonfiguration (settings).
/// </summary>
public class SettingRepository : Repository<Setting>, ISettingRepository
{
    public SettingRepository(AppDbContext context) : base(context) { }

    public async Task<Setting?> GetByKeyAsync(string key)
        => await _dbSet.FirstOrDefaultAsync(s => s.Key == key);

    public async Task UpdateByKeyAsync(string key, string value)
    {
        var setting = await GetByKeyAsync(key);
        if (setting is not null)
        {
            setting.Value = value;
            await UpdateAsync(setting);
        }
    }
}