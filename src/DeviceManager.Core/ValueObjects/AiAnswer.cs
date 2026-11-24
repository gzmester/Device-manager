namespace DeviceManager.Core.ValueObjects;

/// <summary>
/// Svar fra AI-søgningen — selve svaret plus hvad det bygger på, så det kan efterprøves.
/// </summary>
public class AiAnswer
{
    public string Answer { get; set; } = string.Empty;
    public IEnumerable<AiToolCall> ToolsUsed { get; set; } = [];
    public IEnumerable<string> Notes { get; set; } = [];       // Forbehold fra værktøjerne, ordret (ikke AI-formuleret)
    public string Model { get; set; } = string.Empty;
    public long DurationMs { get; set; }
}

/// <summary>
/// Ét værktøjskald AI'en valgte, fx count_devices(status=Aktiv).
/// </summary>
public class AiToolCall
{
    public string Name { get; set; } = string.Empty;
    public IDictionary<string, object?> Args { get; set; } = new Dictionary<string, object?>();
}
