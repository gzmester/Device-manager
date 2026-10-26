using System.Text.Json.Serialization;

namespace DeviceManager.Core.Entities;

/// <summary>
/// Statushistorik for enheder — hver statusændring logges med dato og modifier.
/// </summary>
public class DeviceStatusLog
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public int StatusId { get; set; }
    public DateTime Date { get; set; }
    public string? Modifier { get; set; }

    // Navigation (ignoreret i JSON — undgå cirkulære referencer)
    [JsonIgnore]
    public Device Device { get; set; } = null!;
    public Status Status { get; set; } = null!;
}