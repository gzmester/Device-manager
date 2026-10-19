using System.Text.Json.Serialization;

namespace DeviceManager.Core.Entities;

/// <summary>
/// Refresh-token til session-fornyelse.
/// Access-token (JWT) udløber kort (fx 8 min) — refresh-token gemmes hashed i DB
/// og kan tilgås for at udstede ny access-token uden gen-login.
/// </summary>
public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;   // SHA-256 af raw-refresh-token
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedByIp { get; set; }
    public string? ReplacedByToken { get; set; }            // Token-chain ved rotation
    public DateTime? RevokedAt { get; set; }

    // Navigation
    [JsonIgnore]
    public User User { get; set; } = null!;

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => RevokedAt is null && !IsExpired;
}