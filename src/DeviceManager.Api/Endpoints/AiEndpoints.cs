using DeviceManager.Api.Configuration;
using DeviceManager.Core.Exceptions;
using DeviceManager.Core.Interfaces.Services;

namespace DeviceManager.Api.Endpoints;

/// <summary>
/// AI-søgning — stil spørgsmål om enhederne på almindeligt dansk.
/// Kræver login (alle roller, da den kun læser). Slået fra, medmindre AI_ENABLED=true.
/// </summary>
public static class AiEndpoints
{
    private const int MaxQuestionLength = 300;

    public static void MapAiEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/ai")
                       .WithTags("AI")
                       .RequireAuthorization()
                       .WithOpenApi();

        // GET /api/v1/ai/status — bruges af frontenden til at vise/skjule søgningen
        group.MapGet("/status", (IAiSearchService aiSearch) =>
            Results.Ok(new { enabled = aiSearch.IsEnabled, model = aiSearch.IsEnabled ? aiSearch.Model : null }))
        .WithName("GetAiStatus")
        .WithSummary("Er AI-søgningen slået til?");

        // POST /api/v1/ai/ask
        group.MapPost("/ask", async (AskRequest request, IAiSearchService aiSearch, HttpContext http) =>
        {
            if (!aiSearch.IsEnabled)
                return ServiceUnavailable("AI-søgningen er ikke slået til på serveren.");

            var question = request.Question?.Trim() ?? "";
            if (question.Length == 0 || question.Length > MaxQuestionLength)
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["question"] = [$"Skriv et spørgsmål på 1-{MaxQuestionLength} tegn."]
                });

            try
            {
                var answer = await aiSearch.AskAsync(question, http.RequestAborted);
                return Results.Ok(answer);
            }
            catch (HttpRequestException)
            {
                // Ollama kører ikke, eller modellen er ikke hentet
                return ServiceUnavailable("AI-modellen svarer ikke. Kører Ollama, og er modellen hentet?");
            }
            catch (TaskCanceledException) when (!http.RequestAborted.IsCancellationRequested)
            {
                return ServiceUnavailable("AI-modellen var for længe om at svare. Prøv igen.");
            }        })
        .WithName("AskAi")
        .RequireRateLimiting(RateLimiting.AiAsk)
        .WithSummary("Stil et spørgsmål om enhederne — svaret viser hvilke værktøjer det bygger på");
    }

    private static IResult ServiceUnavailable(string error)
        => Results.Json(new { status = 503, error, timestamp = DateTime.UtcNow }, statusCode: StatusCodes.Status503ServiceUnavailable);
}

public record AskRequest(string? Question);
