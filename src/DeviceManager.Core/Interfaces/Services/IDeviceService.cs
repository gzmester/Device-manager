using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for enhedsoperationer (devices CRUD + søgning + enrichment).
/// Indkapsler forretningslogik og kalder repositories via interfaces.
/// </summary>
public interface IDeviceService
{
    Task<Device?> GetByIdAsync(int id);
    Task<Device?> GetBySerialNumberAsync(string serialNumber);
    Task<Device?> GetByHostnameAsync(string hostname);
    Task<IEnumerable<Device>> SearchAsync(string query, int page, int pageSize);
    Task<IEnumerable<Device>> GetByStatusAsync(string status);
    Task<IEnumerable<Device>> GetByDepartmentAsync(string department);
    Task<Device> CreateAsync(Device device);
    Task UpdateAsync(Device device);
    Task UpdateStatusAsync(int id, string status);
    Task DeleteAsync(int id);
}