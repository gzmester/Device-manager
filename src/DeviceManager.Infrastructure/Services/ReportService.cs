using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;
using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Infrastructure.Services;

/// <summary>
/// Finder afvigelser i enhedsbestanden og returnerer dem som rapporter.
/// Læser kun data (AsNoTracking) — der skrives intet til databasen.
///
/// Nuværende status = seneste post i device_status_logs.
/// Nuværende ejer = seneste tildeling i device_users.
///
/// Rapporttyper der kræver data vi ikke har endnu beregnes ikke her:
/// former-employee (brugerens aktiv-status), overdue (afleveringsfrist)
/// og not-synced (Intune-sync).
/// </summary>
public class ReportService : IReportService
{
    // Grænseværdier
    private const int InactiveLoanDays = 45;
    private const int LongRepairDays = 14;
    private const int IdleStockDays = 90;
    private const int FrequentSwapWindowDays = 30;
    private const int FrequentSwapLimit = 4;
    private const int WarrantyWarningDays = 30;
    private const int ExpectedLifetimeYears = 5;
    private const int ManyDevicesLimit = 3;
    private const int LowStockLimit = 5;

    private readonly IDeviceRepository _deviceRepository;

    public ReportService(IDeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<IEnumerable<DeviceReport>> GetReportsAsync()
    {
        var devices = (await _deviceRepository.GetAllForReportsAsync()).ToList();
        var now = DateTime.UtcNow;
        var reports = new List<DeviceReport>();

        foreach (var device in devices)
        {
            var latestLog = LatestStatusLog(device);
            var status = Normalize(latestLog?.Status.Name);
            var owner = CurrentOwner(device);
            var isActive = status == "aktiv";
            var isRetired = status is "skrotkassen" or "tilrefurb";
            var daysInStatus = latestLog is null ? 0 : (int)(now - latestLog.Date).TotalDays;

            // Inaktiv, men udlånt
            if (isActive && owner is not null && device.DeviceLogon is { } logon
                && (now - logon).TotalDays > InactiveLoanDays)
            {
                var days = (int)(now - logon).TotalDays;
                reports.Add(Create("inactive-loaned", "Advarsel", device, owner, now,
                    $"Ingen login i {days} dage, men enheden er registreret som udlånt."));
            }

            // Længe i reparation
            if (status == "reparation" && daysInStatus > LongRepairDays)
            {
                reports.Add(Create("long-repair", "Advarsel", device, owner, now,
                    $"Har stået i Reparation i {daysInStatus} dage (normalt under {LongRepairDays} dage)."));
            }

            // Længe på lager
            if (status == "lager" && daysInStatus > IdleStockDays)
            {
                reports.Add(Create("idle-stock", "Info", device, owner, now,
                    $"Har ligget på Lager i {daysInStatus} dage uden at blive udleveret."));
            }

            // Hyppige statusskift (ind- og udleveringer)
            var recentChanges = device.DeviceStatusLogs
                .Count(l => (now - l.Date).TotalDays <= FrequentSwapWindowDays);
            if (recentChanges >= FrequentSwapLimit)
            {
                reports.Add(Create("frequent-swaps", "Kritisk", device, owner, now,
                    $"Status er ændret {recentChanges} gange på {FrequentSwapWindowDays} dage. Mon den er defekt?"));
            }

            // Garanti udløber snart
            if (!isRetired && device.Warranty is { } warranty
                && warranty.Date >= now.Date && (warranty.Date - now.Date).TotalDays <= WarrantyWarningDays)
            {
                reports.Add(Create("warranty", "Info", device, owner, now,
                    $"Garantien udløber {warranty:dd.MM.yyyy}."));
            }

            // Over forventet levetid
            var purchased = device.BssDate ?? device.Registration;
            if (!isRetired && purchased is { } bought && bought.AddYears(ExpectedLifetimeYears) < now)
            {
                var years = (int)((now - bought).TotalDays / 365.25);
                reports.Add(Create("end-of-life", "Info", device, owner, now,
                    $"Enheden er {years} år gammel. Kandidat til udskiftning eller Refurb."));
            }

            // Manglende data
            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(device.SerialNumber)) missing.Add("serienummer");
            if (string.IsNullOrWhiteSpace(device.Hostname)) missing.Add("hostname");
            if (latestLog is null) missing.Add("status");
            if (isActive && owner is null) missing.Add("ejer");
            if (missing.Count > 0)
            {
                reports.Add(Create("data-quality", "Advarsel", device, owner, now,
                    $"Mangler {string.Join(", ", missing)}."));
            }
        }

        reports.AddRange(FindDuplicates(devices, d => d.Hostname, "Hostname", now));
        reports.AddRange(FindDuplicates(devices, d => d.SerialNumber, "Serienummer", now));
        reports.AddRange(FindManyDevices(devices, now));
        reports.AddRange(FindLowStock(devices, now));

        return reports;
    }

    // Dublet hostname eller serienummer — én rapport per gruppe
    private static IEnumerable<DeviceReport> FindDuplicates(
        List<Device> devices, Func<Device, string> key, string label, DateTime now)
        => devices
            .Where(d => !string.IsNullOrWhiteSpace(key(d)))
            .GroupBy(d => key(d).Trim(), StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => Create("data-quality", "Advarsel", g.First(), CurrentOwner(g.First()), now,
                $"{label} \"{g.Key}\" findes {g.Count()} gange i registret.",
                idSuffix: $"dup-{label.ToLowerInvariant()}-{g.Key}"));

    // Mange aktive enheder på én person (AUID)
    private static IEnumerable<DeviceReport> FindManyDevices(List<Device> devices, DateTime now)
        => devices
            .Where(d => Normalize(LatestStatusLog(d)?.Status.Name) == "aktiv")
            .Select(d => (Device: d, Owner: CurrentOwner(d)))
            .Where(x => x.Owner is not null)
            .GroupBy(x => x.Owner!, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > ManyDevicesLimit)
            .Select(g =>
            {
                var categories = g
                    .GroupBy(x => x.Device.Category?.Name ?? "Ukendt")
                    .Select(c => $"{c.Count()} {c.Key}");
                return new DeviceReport(
                    $"many-devices-{g.Key}", "many-devices", "Advarsel", "Ny", null,
                    $"{g.Count()} enheder", "—", g.Key, now,
                    $"Medarbejderen har {g.Count()} aktive enheder ({string.Join(", ", categories)}).");
            });

    // Lav reservebeholdning per kategori
    private static IEnumerable<DeviceReport> FindLowStock(List<Device> devices, DateTime now)
        => devices
            .Where(d => d.Category is not null && !string.IsNullOrWhiteSpace(d.Category.Name))
            .GroupBy(d => d.Category!.Name.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => (Category: g.Key, InStock: g.Count(d => Normalize(LatestStatusLog(d)?.Status.Name) == "lager")))
            .Where(x => x.InStock < LowStockLimit)
            .Select(x => new DeviceReport(
                $"low-stock-{x.Category}", "low-stock", "Advarsel", "Ny", null,
                $"Lager: {x.Category}", $"{x.InStock} på lager", null, now,
                $"Kun {x.InStock} {x.Category} på lager — under minimumsgrænsen på {LowStockLimit}."));

    private static DeviceReport Create(
        string type, string severity, Device device, string? owner, DateTime now, string message, string? idSuffix = null)
        => new(
            $"{type}-{idSuffix ?? device.Id.ToString()}",
            type, severity, "Ny", device.Id,
            string.IsNullOrWhiteSpace(device.Hostname) ? "—" : device.Hostname,
            string.IsNullOrWhiteSpace(device.SerialNumber) ? "—" : device.SerialNumber,
            owner, now, message);

    // Nuværende status = seneste post i statusloggen (samme regel som EmployeeRepository)
    private static DeviceStatusLog? LatestStatusLog(Device device)
        => device.DeviceStatusLogs
            .OrderByDescending(l => l.Date).ThenByDescending(l => l.Id)
            .FirstOrDefault();

    // Nuværende ejer = seneste tildeling
    private static string? CurrentOwner(Device device)
        => device.DeviceUsers
            .Where(u => !string.IsNullOrWhiteSpace(u.Auid))
            .OrderByDescending(u => u.AssignedDate).ThenByDescending(u => u.Id)
            .Select(u => u.Auid.Trim())
            .FirstOrDefault();

    private static string Normalize(string? status)
        => (status ?? "").Trim().ToLowerInvariant().Replace("_", "").Replace(" ", "");
}
