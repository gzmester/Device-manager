using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for brugeroversigten. Brugere udledes af itreg grupperet på AUID.
/// </summary>
public interface IUserService
{
    Task<PagedResult<UserSummary>> GetUsersAsync(string? search, string? department, bool? active, int page, int pageSize);
    Task<UserDetail?> GetByAuidAsync(string auid);
    Task<UserStats> GetStatsAsync();
}
