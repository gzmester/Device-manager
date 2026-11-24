using DeviceManager.Core.ValueObjects;

namespace DeviceManager.Core.Interfaces.Services;

/// <summary>
/// AI-søgning: besvarer spørgsmål om enhederne på almindeligt dansk.
/// Læser kun data — ændrer intet i databasen.
/// </summary>
public interface IAiSearchService
{
    /// <summary>Slået til via AI_ENABLED i .env</summary>
    bool IsEnabled { get; }

    /// <summary>Navnet på den AI-model der bruges, fx qwen2.5:3b</summary>
    string Model { get; }

    Task<AiAnswer> AskAsync(string question, CancellationToken cancellationToken = default);
}
