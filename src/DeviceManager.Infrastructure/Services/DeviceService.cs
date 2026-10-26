using DeviceManager.Core.Entities;
using DeviceManager.Core.Enums;
using DeviceManager.Core.Exceptions;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IDeviceService.
/// Indkapsler forretningslogik for enhedsoperationer.
/// </summary>
public class DeviceService : IDeviceService
{
    private readonly IItregRepository _deviceRepository;

    public DeviceService(IItregRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<Itreg?> GetByIdAsync(int id)
        => await _deviceRepository.GetByIdAsync(id);

    public async Task<Itreg?> GetBySerialNumberAsync(string serialNumber)
        => await _deviceRepository.GetBySerialNumberAsync(serialNumber);

    public async Task<Itreg?> GetByHostnameAsync(string hostname)
        => await _deviceRepository.GetByHostnameAsync(hostname);

    public async Task<IEnumerable<Itreg>> SearchAsync(string query, int page, int pageSize)
        => await _deviceRepository.SearchAsync(query, page, pageSize);

    public async Task<IEnumerable<Itreg>> GetByStatusAsync(string status)
        => await _deviceRepository.GetByStatusAsync(status);

    public async Task<IEnumerable<Itreg>> GetByDepartmentAsync(string department)
        => await _deviceRepository.GetByDepartmentAsync(department);

    public async Task<Itreg> CreateAsync(Itreg device)
        => await _deviceRepository.AddAsync(device);

    public async Task UpdateAsync(Itreg device)
        => await _deviceRepository.UpdateAsync(device);

    public async Task UpdateStatusAsync(int id, string status)
    {
        if (!Enum.TryParse<DeviceStatus>(status, ignoreCase: false, out _) || int.TryParse(status, out _))
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["status"] = [$"Ugyldig status. Gyldige værdier: {string.Join(", ", Enum.GetNames<DeviceStatus>())}"]
            });

        var device = await _deviceRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Itreg), id);
        device.Status = status;
        await _deviceRepository.UpdateAsync(device);
    }

    public async Task DeleteAsync(int id)
        => await _deviceRepository.DeleteAsync(id);
}