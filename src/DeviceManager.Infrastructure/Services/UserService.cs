using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;
using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IUserService.
/// Brugere udledes af itreg grupperet på AUID.
/// </summary>
public class UserService : IUserService
{
    private const int MaxPageSize = 100;

    private readonly IItregRepository _deviceRepository;

    public UserService(IItregRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<PagedResult<UserSummary>> GetUsersAsync(
        string? search, string? department, bool? active, int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        return await _deviceRepository.GetUsersAsync(search?.Trim(), department, active, page, pageSize);
    }

    public async Task<UserDetail?> GetByAuidAsync(string auid)
    {
        var devices = (await _deviceRepository.GetByAuidAsync(auid)).ToList();
        if (devices.Count == 0)
            return null;

        // Samme regler som grupperingen i repository'et
        var user = new UserSummary
        {
            Auid = auid.Trim(),
            Name = devices.Max(d => d.Name),
            Department = devices.Max(d => d.Department),
            DeviceCount = devices.Count,
            ActiveDeviceCount = devices.Count(d => d.UserActive == "yes"),
            LastLogon = devices.Max(d => d.UserLogon)
        };

        return new UserDetail { User = user, Devices = devices };
    }

    public async Task<UserStats> GetStatsAsync()
    {
        var users = (await _deviceRepository.GetAllUsersAsync()).ToList();

        return new UserStats
        {
            TotalUsers = users.Count,
            ActiveUsers = users.Count(u => u.IsActive),
            MultiDeviceUsers = users.Count(u => u.DeviceCount > 1),
            InactiveUsers = users.Count(u => !u.IsActive),
            Departments = await _deviceRepository.GetDepartmentsAsync()
        };
    }
}
