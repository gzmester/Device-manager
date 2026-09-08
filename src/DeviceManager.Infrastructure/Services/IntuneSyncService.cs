using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Implementering af IIntuneSyncService.
/// Henter managed devices fra MS Graph API og opdaterer itreg.
/// </summary>
public class IntuneSyncService : IIntuneSyncService
{
    // TODO: Inject MsGraphClient når implementeret

    public async Task SyncDeviceBySerialNumberAsync(string serialNumber)
    {
        // TODO: Hent device fra Intune via MS Graph API
        // TODO: Opdater itreg med Intune-data
        await Task.CompletedTask;
    }

    public async Task SyncAllDevicesAsync()
    {
        // TODO: Hent alle devices fra Intune
        // TODO: Batch-opdater itreg
        await Task.CompletedTask;
    }
}