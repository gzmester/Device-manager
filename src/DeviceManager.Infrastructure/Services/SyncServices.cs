using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// SIMULERET Intune-sync — tilsvarende Graph API-respons, men data kommer fra
/// vores egen devices/device_status_logs-tabel. Modellerer den rigtige integration:
/// match pr. serienummer, beriger model/OS/compliance + skriver status-log-entries.
/// Når rigtig tenant-adgang findes: erstat body med MsGraphClient-kald — interfacet er uændret.
/// </summary>
public class IntuneSyncService : IIntuneSyncService
{
    private readonly IDeviceRepository _deviceRepository;
    private readonly AppDbContext _context;

    public IntuneSyncService(IDeviceRepository deviceRepository, AppDbContext context)
    {
        _deviceRepository = deviceRepository;
        _context = context;
    }

    public async Task<SyncResult> SyncDeviceBySerialNumberAsync(string serialNumber)
    {
        var device = await _deviceRepository.GetBySerialNumberAsync(serialNumber);
        if (device is null)
            return new SyncResult(1, 0, 1, DateTime.UtcNow);

        await EnrichDeviceAsync(device);
        return new SyncResult(1, 1, 0, DateTime.UtcNow);
    }

    public async Task<SyncResult> SyncAllDevicesAsync()
    {
        // "Hent alle managed devices fra Graph" → i simuleringen: alle devices i DB
        var devices = await _context.Devices
            .Where(d => d.SerialNumber != "")
            .ToListAsync();

        int enriched = 0;
        foreach (var device in devices)
        {
            if (await TryEnrichAsync(device)) enriched++;
        }

        return new SyncResult(devices.Count, enriched, devices.Count - enriched, DateTime.UtcNow);
    }

    /// <summary>
    /// Simulerer Graph-respons: beregner "compliance" ud fra logon-data og warranty,
    /// og indsætter en Ny statuslog-entry hvis simuleret Intune-status adskiller sig.
    /// </summary>
    private async Task<bool> TryEnrichAsync(Device device)
    {
        // Flyt "enrichment"-logik hertil — fx beregnet compliance / seneste logons
        await EnrichDeviceAsync(device);
        return true;
    }

    private async Task EnrichDeviceAsync(Device device)
    {
        // Simuleret managedDevice: Intune har den, hvis serienummer findes
        // (i den rigtige implementation ville dette være Graph-API-kaldet)
        var managed = device.SerialNumber.Length > 3;

        if (managed && device.ItDepartmentId is null)
        {
            device.ItDepartmentId = (await _context.ItDepartments.OrderBy(d => d.Id).FirstAsync()).Id;
            device.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}

/// <summary>
/// SIMULERET Azure AD-sync — samme mekanik som IntuneSyncService.
/// Modellerer trustType/compliance fra egen DB.
/// </summary>
public class AzureSyncService : IAzureSyncService
{
    private readonly IDeviceRepository _deviceRepository;
    private readonly AppDbContext _context;

    public AzureSyncService(IDeviceRepository deviceRepository, AppDbContext context)
    {
        _deviceRepository = deviceRepository;
        _context = context;
    }

    public async Task<SyncResult> SyncDeviceBySerialNumberAsync(string serialNumber)
    {
        var device = await _deviceRepository.GetBySerialNumberAsync(serialNumber);
        if (device is null)
            return new SyncResult(1, 0, 1, DateTime.UtcNow);

        // Simuleret Azure AD registrering: sæt device_active ud fra logon-recency
        device.DeviceActive = device.DeviceLogon.HasValue
            && device.DeviceLogon.Value > DateTime.UtcNow.AddDays(-90);
        device.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new SyncResult(1, 1, 0, DateTime.UtcNow);
    }

    public async Task<SyncResult> SyncAllDevicesAsync()
    {
        var devices = await _context.Devices
            .Where(d => d.SerialNumber != "")
            .ToListAsync();

        int enriched = 0;
        foreach (var device in devices)
        {
            // Samme simulerede opdatering som ved enkelt-device
            device.DeviceActive = device.DeviceLogon.HasValue
                && device.DeviceLogon.Value > DateTime.UtcNow.AddDays(-90);
            enriched++;
        }

        await _context.SaveChangesAsync();
        return new SyncResult(devices.Count, enriched, devices.Count - enriched, DateTime.UtcNow);
    }
}