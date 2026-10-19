namespace DeviceManager.Core.Entities;

using System.Text.Json.Serialization;

/// <summary>
/// Lookup-tabel for enhedsstatus (Aktiv, Til_Refurb, Skrotkassen, etc.).
/// </summary>
public class Status : ILookupEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation (ignoreret i JSON — undgå cirkulære referencer)
    [JsonIgnore]
    public ICollection<DeviceStatusLog> DeviceStatusLogs { get; set; } = [];
}