using DeviceManager.Core.Entities;
using DeviceManager.Core.Interfaces.Repositories;

namespace DeviceManager.Api.Middleware;

/// <summary>
/// Audit logging middleware — logger alle API-kald til api_request_log.
/// Demonstrerer Clean Architecture: middleware bruger repository via interface.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IApiRequestLogRepository logRepository)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

        var log = new ApiRequestLog
        {
            ApiKeyId = (context.Items["ApiKey"] as ApiKey)?.Id,
            Method = context.Request.Method,
            Path = context.Request.Path,
            StatusCode = context.Response.StatusCode,
            ResponseTimeMs = stopwatch.ElapsedMilliseconds,
            IpAddress = context.Connection.RemoteIpAddress?.ToString(),
            UserAgent = context.Request.Headers.UserAgent.ToString(),
            RequestedAt = DateTime.UtcNow
        };

        // Log synkront — Task.Run med scoped repository kaster ObjectDisposedException
        // (scope rives ned når response er sendt). Kostede ca. 1ms ekstra pr. request.
        try
        {
            await logRepository.AddAsync(log);
        }
        catch
        {
            // Log-fejl skal aldrig bryde request-flowet
        }
    }
}