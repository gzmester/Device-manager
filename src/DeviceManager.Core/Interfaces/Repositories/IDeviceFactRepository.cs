using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Core.Interfaces.Repositories;

/// <summary>
/// Henter enhederne i en flad form til AI-søgningens værktøjer.
/// </summary>
public interface IDeviceFactRepository
{
    Task<IReadOnlyList<DeviceFact>> GetAllAsync(CancellationToken cancellationToken = default);
}
