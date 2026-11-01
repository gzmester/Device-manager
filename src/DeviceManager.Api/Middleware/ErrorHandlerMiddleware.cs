using System.Net;
using System.Text.Json;

namespace DeviceManager.Api.Middleware;

/// <summary>
/// Global error handling middleware — standardiseret fejlformat.
/// </summary>
public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            DeviceManager.Core.Exceptions.NotFoundException => (HttpStatusCode.NotFound, exception.Message),
            DeviceManager.Core.Exceptions.ValidationException => (HttpStatusCode.BadRequest, exception.Message),
            DeviceManager.Core.Exceptions.UnauthorizedException => (HttpStatusCode.Unauthorized, exception.Message),
            _ => (HttpStatusCode.InternalServerError, "Der opstod en uventet fejl.")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            status = (int)statusCode,
            error = message,
            // Feltfejl (fx { "email": ["Ugyldig email."] }) så frontend kan vise dem ved feltet
            errors = (exception as DeviceManager.Core.Exceptions.ValidationException)?.Errors,
            timestamp = DateTime.UtcNow
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}