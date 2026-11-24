using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;
using DeviceManager.Infrastructure.Repositories;
using DeviceManager.Infrastructure.Services.Ai;
using DotNetEnv;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace DeviceManager.Api.Configuration;

/// <summary>
/// Registrering af AI-søgningen. Slået FRA som standard — sæt AI_ENABLED=true i .env
/// og kør Ollama lokalt (https://ollama.com) med modellen fra AI_MODEL.
/// </summary>
public static class AiSearchSetup
{
    public static IServiceCollection AddAiSearch(this IServiceCollection services)
    {
        var options = new AiSearchOptions
        {
            Enabled = Env.GetBool("AI_ENABLED", false),
            OllamaUrl = Env.GetString("OLLAMA_URL", "http://localhost:11434"),
            Model = Env.GetString("AI_MODEL", "qwen2.5:3b")
        };

        services.AddSingleton(options);

        // Ollama via Microsoft.Extensions.AI — IChatClient kan byttes til en anden udbyder
        // uden at ændre AiSearchService. Opretter ingen forbindelse før første spørgsmål.
        // CPU-modeller kan være langsomme, derfor lang timeout.
        services.AddSingleton<IChatClient>(_ => new OllamaApiClient(
            new HttpClient { BaseAddress = new Uri(options.OllamaUrl), Timeout = TimeSpan.FromMinutes(3) },
            options.Model));

        services.AddScoped<IDeviceFactRepository, DeviceFactRepository>();
        services.AddScoped<IAiSearchService, AiSearchService>();

        return services;
    }
}
