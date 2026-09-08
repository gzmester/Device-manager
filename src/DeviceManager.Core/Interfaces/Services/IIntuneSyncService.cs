namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for Intune-sync — henter managed devices fra MS Graph API.
/// </summary>
public interface IIntuneSyncService
{
    Task SyncDeviceBySerialNumberAsync(string serialNumber);
    Task SyncAllDevicesAsync();
}