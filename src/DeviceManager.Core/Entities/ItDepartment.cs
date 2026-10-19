namespace DeviceManager.Core.Entities;

using System.Text.Json.Serialization;

/// <summary>
/// Lookup-tabel for IT-afdelinger (fx "1854").
/// </summary>
public class ItDepartment : ILookupEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation (ignoreret i JSON — undgå cirkulære referencer)
    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = [];
}