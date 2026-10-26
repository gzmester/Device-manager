namespace DeviceManager.Core.Entities;

/// <summary>
/// Audit log for alle API-kald.
/// Tracker method, path, status code, response time, IP og user agent.
/// </summary>
public class ApiRequestLog
{
    public int Id { get; set; }
    public int? ApiKeyId { get; set; }
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public long? ResponseTimeMs { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime RequestedAt { get; set; }

    // Navigation
    public ApiKey? ApiKey { get; set; }
}