namespace DeviceManager.Core.Entities;

/// <summary>
/// Systemkonfiguration som key/value pairs.
/// </summary>
public class Setting
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
}