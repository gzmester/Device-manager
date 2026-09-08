using DeviceManager.Api.Configuration;
using DeviceManager.Api.Endpoints;
using DeviceManager.Api.Middleware;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ═══════════════════════════════════════════════════════════
// SERVICE REGISTRATION — Clean Architecture Dependency Inversion
// Core-interfaces → Infrastructure-implementeringer via DI
// ═══════════════════════════════════════════════════════════

// Database — EF Core med MySQL (Pomelo)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

// Repositories — Infrastructure implementeringer af Core-interfaces
builder.Services.AddRepositories();

// Services — Infrastructure implementeringer af Core-interfaces
builder.Services.AddApplicationServices();

// OpenAPI / Swagger
builder.Services.AddOpenApi();

// CORS — tillad Vue frontend i development
builder.Services.AddCors(options =>
{
    options.AddPolicy("VueApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")  // Vite dev server
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// ═══════════════════════════════════════════════════════════
// MIDDLEWARE PIPELINE
// ═══════════════════════════════════════════════════════════

// Global error handling (først i pipeline)
app.UseMiddleware<ErrorHandlerMiddleware>();

// CORS
app.UseCors("VueApp");

// API-nøgle autentifikation
app.UseMiddleware<ApiKeyMiddleware>();

// Audit logging
app.UseMiddleware<RequestLoggingMiddleware>();

// Swagger i development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Device Manager API v1");
    });
}

// HTTPS redirect
app.UseHttpsRedirection();

// ═══════════════════════════════════════════════════════════
// ENDPOINTS — Minimal API
// ═══════════════════════════════════════════════════════════

app.MapDeviceEndpoints();
app.MapApiKeyEndpoints();
app.MapSettingEndpoints();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }))
   .WithTags("Health")
   .WithOpenApi();

app.Run();
