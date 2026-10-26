namespace DeviceManager.Core.Entities;

using System.Text.Json.Serialization;

/// <summary>
/// Lookup-tabel for enhedskategorier (computer, Mac, iPhone, etc.).
/// </summary>
public class Category : ILookupEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation (ignoreret i JSON — undgå cirkulære referencer)
    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = [];
}