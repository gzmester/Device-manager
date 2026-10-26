using DeviceManager.Core.Entities;
using DeviceManager.Core.Exceptions;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IDeviceService.
/// Indkapsler forretningslogik for enhedsoperationer (devices-tabel).
/// </summary>
public class DeviceService : IDeviceService
{
    private readonly IDeviceRepository _deviceRepository;

    public DeviceService(IDeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<Device?> GetByIdAsync(int id)
        => await _deviceRepository.GetByIdAsync(id);

    public async Task<Device?> GetBySerialNumberAsync(string serialNumber)
        => await _deviceRepository.GetBySerialNumberAsync(serialNumber);

    public async Task<Device?> GetByHostnameAsync(string hostname)
        => await _deviceRepository.GetByHostnameAsync(hostname);

    public async Task<IEnumerable<Device>> SearchAsync(string query, int page, int pageSize)
        => await _deviceRepository.SearchAsync(query, page, pageSize);

    public async Task<IEnumerable<Device>> GetByStatusAsync(string status)
        => await _deviceRepository.GetByStatusAsync(status);

    public async Task<IEnumerable<Device>> GetByDepartmentAsync(string department)
        => await _deviceRepository.GetByDepartmentAsync(department);

    public async Task<Device> CreateAsync(Device device)
        => await _deviceRepository.AddAsync(device);

    public async Task UpdateAsync(Device device)
        => await _deviceRepository.UpdateAsync(device);

    public async Task UpdateStatusAsync(int id, string status)
    {
        var device = await _deviceRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Device), id);

        // Tilføj ny status-entry i log i stedet for at overskrive — bevarer historik
        await _deviceRepository.AddStatusLogAsync(device.Id, status);
    }

    public async Task DeleteAsync(int id)
        => await _deviceRepository.DeleteAsync(id);
}