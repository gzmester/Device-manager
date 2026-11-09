using System.Text.Json.Serialization;

namespace DeviceManager.Core.Entities;

/// <summary>
/// API-nøgler med SHA-256 hashing, rolle-binding og udløb.
/// Prefix (tbx_...) bruges til hurtigt opslag før hash-validering.
/// </summary>
public class ApiKey
{
    public int Id { get; set; }
    public string KeyPrefix { get; set; } = string.Empty;     // Første 8 tegn (fx "tbx_abc1")
    [JsonIgnore]                                                // Sendes aldrig ud i API-svar
    public string KeyHash { get; set; } = string.Empty;        // SHA-256 hash af hele nøglen
    public int RoleId { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool? IsActive { get; set; } = true;  // Nullable i DB (tinyint(1), default 1)

    // Navigation
    public Role Role { get; set; } = null!;
    [JsonIgnore]
    public ICollection<ApiRequestLog> RequestLogs { get; set; } = [];
}