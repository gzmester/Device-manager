using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// Service der finder afvigelser i enhedsbestanden.
/// Læser kun data — ændrer intet i databasen.
/// </summary>
public interface IReportService
{
    Task<IEnumerable<DeviceReport>> GetReportsAsync();
}
