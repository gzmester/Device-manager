using System.Security.Claims;
using System.Threading.RateLimiting;
using DotNetEnv;
using Microsoft.AspNetCore.RateLimiting;

namespace DeviceManager.Api.Configuration;

/// <summary>
/// Rate limiting — beskytter login mod gætteangreb (brute force) og AI-søgningen
/// mod overbelastning (hvert spørgsmål er tungt for AI-modellen).
/// Brug fx .RequireRateLimiting(RateLimiting.Login) på et endpoint.
/// </summary>
public static class RateLimiting
{
    public const string Login = "Login";
    public const string AiAsk = "AiAsk";

    public static IServiceCollection AddRateLimitPolicies(this IServiceCollection services)
    {
        // LOGIN_RATE_LIMIT i .env: antal loginforsøg pr. IP pr. minut (default 10).
        // Ikke for lavt — på skolens net deler mange brugere samme offentlige IP.
        var loginLimit = Env.GetInt("LOGIN_RATE_LIMIT", 10);

        // AI_RATE_LIMIT i .env: antal AI-spørgsmål pr. bruger pr. minut (default 10)
        var aiLimit = Env.GetInt("AI_RATE_LIMIT", 10);

        return services.AddRateLimiter(options =>
        {
            // Én tæller pr. klient-IP, nulstilles hvert minut
            options.AddPolicy(Login, http => RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: http.Connection.RemoteIpAddress?.ToString() ?? "ukendt",
                factory: _ => PerMinute(loginLimit)));

            // Én tæller pr. bruger (fra login), ellers pr. IP
            options.AddPolicy(AiAsk, http => RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: http.User.FindFirstValue(ClaimTypes.NameIdentifier)
                              ?? http.User.FindFirstValue("sub")
                              ?? http.Connection.RemoteIpAddress?.ToString()
                              ?? "ukendt",
                factory: _ => PerMinute(aiLimit)));

            // Afvist → 429 med samme JSON-form som resten af API'ets fejl
            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

                var isAi = context.HttpContext.Request.Path.StartsWithSegments("/api/v1/ai");
                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    status = StatusCodes.Status429TooManyRequests,
                    error = isAi
                        ? "For mange spørgsmål på kort tid. Vent et minut og prøv igen."
                        : "For mange loginforsøg. Vent et minut og prøv igen.",
                    timestamp = DateTime.UtcNow
                }, ct);
            };
        });
    }

    private static FixedWindowRateLimiterOptions PerMinute(int limit) => new()
    {
        PermitLimit = limit,
        Window = TimeSpan.FromMinutes(1),
        QueueLimit = 0
    };
}
