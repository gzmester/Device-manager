namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service for Azure AD sync — henter device registrations fra MS Graph API.
/// </summary>
public interface IAzureSyncService
{
    Task SyncDeviceBySerialNumberAsync(string serialNumber);
    Task SyncAllDevicesAsync();
}