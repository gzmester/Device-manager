using DeviceManager.Api.Configuration;
using DeviceManager.Api.Endpoints;
using DeviceManager.Api.Middleware;
using DeviceManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using DotNetEnv;

// ═══════════════════════════════════════════════════════════
// LOAD .env — secrets må IKKE hardcodes
// .env filen er ekskluderet fra git via .gitignore
// Brug .env.example som skabelon for nye udviklere
// ═══════════════════════════════════════════════════════════
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// ═══════════════════════════════════════════════════════════
// SERVICE REGISTRATION — Clean Architecture Dependency Inversion
// Core-interfaces → Infrastructure-implementeringer via DI
// ═══════════════════════════════════════════════════════════

// Database — EF Core med MySQL (Pomelo)
// Connection string bygges fra .env variabler — ingen hardcodede secrets
var connectionString = $"Server={Env.GetString("DB_SERVER")};" +
                       $"Port={Env.GetString("DB_PORT", "3306")};" +
                       $"Database={Env.GetString("DB_NAME")};" +
                       $"Uid={Env.GetString("DB_USER")};" +
                       $"Pwd={Env.GetString("DB_PASSWORD")};";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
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

// API-nøgle autentifikation + audit logging
// Kræver tabellerne api_keys og api_request_log. Sæt AUTH_ENABLED=false i .env
// for at køre uden (fx mod en database der kun har itreg).
if (Env.GetBool("AUTH_ENABLED", true))
{
    app.UseMiddleware<ApiKeyMiddleware>();
    app.UseMiddleware<RequestLoggingMiddleware>();
}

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
app.MapUserEndpoints();
app.MapApiKeyEndpoints();
app.MapSettingEndpoints();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }))
   .WithTags("Health")
   .WithOpenApi();

app.Run();
