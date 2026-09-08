namespace DeviceManager.Core.Entities;

/// <summary>
/// Brugerroller med permissions (admin, manager, viewer).
/// </summary>
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Permissions { get; set; } = string.Empty; // JSON eller kommasepareret

    // Navigation
    public ICollection<ApiKey> ApiKeys { get; set; } = [];
}