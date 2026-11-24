namespace DeviceManager.Infrastructure.Services.Ai;

/// <summary>
/// Indstillinger for AI-søgningen — læses fra .env (AI_ENABLED, OLLAMA_URL, AI_MODEL).
/// </summary>
public class AiSearchOptions
{
    public bool Enabled { get; set; }
    public string OllamaUrl { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "qwen2.5:3b";
}
