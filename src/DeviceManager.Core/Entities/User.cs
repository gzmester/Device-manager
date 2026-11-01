using System.Text.Json.Serialization;

namespace DeviceManager.Core.Entities;

/// <summary>
/// Brugerkonto til login i Device Manager.
/// Adskiller sig fra ApiKey (machine-to-machine) og DeviceUser (tildeling af enheder).
/// Kobles til roles med role_id — permissions arves fra rollen.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    [JsonIgnore]  // Må aldrig sendes ud af API'et
    public string PasswordHash { get; set; } = string.Empty;  // PBKDF2$100000$salt$hash
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public int RoleId { get; set; }
    public bool? IsActive { get; set; } = true;               // Nullable i DB (tinyint)
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Role Role { get; set; } = null!;
    [JsonIgnore]
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];

    /// <summary>Role-name (admin/manager/viewer) — cached af AuthService til JWT-claims.</summary>
    [JsonIgnore]
    public string RoleName => Role?.Name ?? string.Empty;
}