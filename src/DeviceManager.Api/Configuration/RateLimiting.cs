using System.Threading.RateLimiting;
using DotNetEnv;
using Microsoft.AspNetCore.RateLimiting;

namespace DeviceManager.Api.Configuration;

/// <summary>
/// Rate limiting — beskytter login mod gætteangreb (brute force).
/// Brug fx .RequireRateLimiting(RateLimiting.Login) på et endpoint.
/// </summary>
public static class RateLimiting
{
    public const string Login = "Login";

    public static IServiceCollection AddRateLimitPolicies(this IServiceCollection services)
    {
        // LOGIN_RATE_LIMIT i .env: antal loginforsøg pr. IP pr. minut (default 10).
        // Ikke for lavt — på skolens net deler mange brugere samme offentlige IP.
        var permitLimit = Env.GetInt("LOGIN_RATE_LIMIT", 10);

        return services.AddRateLimiter(options =>
        {
            // Én tæller pr. klient-IP, nulstilles hvert minut
            options.AddPolicy(Login, http => RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: http.Connection.RemoteIpAddress?.ToString() ?? "ukendt",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

            // Afvist → 429 med samme JSON-form som resten af API'ets fejl
            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    status = StatusCodes.Status429TooManyRequests,
                    error = "For mange loginforsøg. Vent et minut og prøv igen.",
                    timestamp = DateTime.UtcNow
                }, ct);
            };
        });
    }
}
