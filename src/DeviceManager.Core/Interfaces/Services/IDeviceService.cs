using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for enhedsoperationer (itreg CRUD + søgning + enrichment).
/// Indkapsler forretningslogik og kalder repositories via interfaces.
/// </summary>
public interface IDeviceService
{
    Task<Itreg?> GetByIdAsync(int id);
    Task<Itreg?> GetBySerialNumberAsync(string serialNumber);
    Task<Itreg?> GetByHostnameAsync(string hostname);
    Task<IEnumerable<Itreg>> SearchAsync(string query, int page, int pageSize);
    Task<IEnumerable<Itreg>> GetByStatusAsync(string status);
    Task<IEnumerable<Itreg>> GetByDepartmentAsync(string department);
    Task<Itreg> CreateAsync(Itreg device);
    Task UpdateAsync(Itreg device);
    Task UpdateStatusAsync(int id, string status);
    Task DeleteAsync(int id);
}