namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// Én afvigelse fundet i enhedsbestanden (vises på Reports-siden).
/// Rapporter gemmes ikke i databasen — de beregnes ud fra itreg ved hvert kald.
/// </summary>
public record DeviceReport(
    string Id,
    string Type,
    string Severity,
    string Status,
    int? DeviceId,
    string Hostname,
    string SerialNumber,
    string? Owner,
    DateTime DetectedAt,
    string Message);
