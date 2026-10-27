using DeviceManager.Core.Entities;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Specifikt repository for devices med søgefunktioner.
/// Udvider den generiske IRepository med domæne-specifikke metoder.
/// </summary>
public interface IDeviceRepository : IRepository<Device>
{
    Task<Device?> GetBySerialNumberAsync(string serialNumber);
    Task<Device?> GetByHostnameAsync(string hostname);
    Task<IEnumerable<Device>> SearchAsync(string query, int page, int pageSize);
    Task<IEnumerable<Device>> GetByStatusAsync(string status);
    Task<IEnumerable<Device>> GetByDepartmentAsync(string department);
    Task AddStatusLogAsync(int deviceId, string status);
    Task<IEnumerable<Device>> GetAllForReportsAsync();
}