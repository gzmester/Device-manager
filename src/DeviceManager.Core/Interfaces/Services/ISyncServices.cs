namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Resultat af en Intune-synkronisering (simuleret mod lokal DB).
/// </summary>
public record SyncResult(
    int DevicesChecked,
    int DevicesEnriched,
    int DevicesNotFound,
    DateTime SyncedAt,
    string Source = "LocalSimulation");

/// <summary>
/// Service for Intune-sync.
/// ⚠️ SIMULERET: Henter "managed devices" fra devicemanager_rasmus-devices-tabellen
/// (den lokal DB REPLACER MS Graph API, indtil rigtig tenant-adgang findes).
/// Interface er identisk med en rigtig Graph-implementering — bytter bare klienten ud.
/// </summary>
public interface IIntuneSyncService
{
    /// <summary>Simulerer hentning af Intune-device pr. serienummer + beriger device-rækken.</summary>
    Task<SyncResult> SyncDeviceBySerialNumberAsync(string serialNumber);

    /// <summary>Simulerer batch-sync af alle devices.</summary>
    Task<SyncResult> SyncAllDevicesAsync();
}

/// <summary>
/// Service for Azure AD sync — samme simuleret-principp som Intune.
/// </summary>
public interface IAzureSyncService
{
    /// <summary>Simulerer Azure AD-device-opslag pr. serienummer.</summary>
    Task<SyncResult> SyncDeviceBySerialNumberAsync(string serialNumber);

    /// <summary>Simulerer batch-opslag af alle devices.</summary>
    Task<SyncResult> SyncAllDevicesAsync();
}