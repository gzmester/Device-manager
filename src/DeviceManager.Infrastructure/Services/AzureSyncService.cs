using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IAzureSyncService.
/// Henter device registrations fra Azure AD via MS Graph API.
/// </summary>
public class AzureSyncService : IAzureSyncService
{
    // TODO: Inject MsGraphClient når implementeret

    public async Task SyncDeviceBySerialNumberAsync(string serialNumber)
    {
        // TODO: Hent device fra Azure AD via MS Graph API
        // TODO: Opdater itreg med Azure AD-data
        await Task.CompletedTask;
    }

    public async Task SyncAllDevicesAsync()
    {
        // TODO: Hent alle devices fra Azure AD
        // TODO: Batch-opdater itreg
        await Task.CompletedTask;
    }
}