using DeviceManager.Core.Entities;
using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Specifikt repository for itreg-enheder med søgefunktioner.
/// Udvider den generiske IRepository med domæne-specifikke metoder.
/// </summary>
public interface IItregRepository : IRepository<Itreg>
{
    Task<Itreg?> GetBySerialNumberAsync(string serialNumber);
    Task<Itreg?> GetByHostnameAsync(string hostname);
    Task<IEnumerable<Itreg>> SearchAsync(string query, int page, int pageSize);
    Task<IEnumerable<Itreg>> GetByStatusAsync(string status);
    Task<IEnumerable<Itreg>> GetByDepartmentAsync(string department);

    // Brugere — itreg grupperet på AUID
    Task<PagedResult<UserSummary>> GetUsersAsync(string? search, string? department, bool? active, int page, int pageSize);
    Task<IEnumerable<UserSummary>> GetAllUsersAsync();
    Task<IEnumerable<Itreg>> GetByAuidAsync(string auid);
    Task<IEnumerable<string>> GetDepartmentsAsync();
}