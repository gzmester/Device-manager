using System.Text;
using DeviceManager.Api.Configuration;
using DeviceManager.Api.Endpoints;
using DeviceManager.Api.Middleware;
using DeviceManager.Core.Interfaces.Repositories;
using DeviceManager.Core.Interfaces.Services;
using DeviceManager.Infrastructure.Data;
using DeviceManager.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using DotNetEnv;;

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
    )
    // DB bruger snake_case-navne (device_users, key_hash, created_at...) —
    // NamingConventions sørger for at mappe PascalCase-properties korrekt
    .UseSnakeCaseNamingConvention());

// Repositories — Infrastructure implementeringer af Core-interfaces
builder.Services.AddRepositories();

// Services — Infrastructure implementeringer af Core-interfaces
builder.Services.AddApplicationServices();

// AI-søgning (Ollama) — slået fra medmindre AI_ENABLED=true (se Configuration/AiSearchSetup.cs)
builder.Services.AddAiSearch();

// ═════════════════════════════════════════════════════════
// JWT-AUTHENTICATION — Bearer-tokens fra /auth/login
// ═════════════════════════════════════════════════════════
var jwtKey = Env.GetString("JWT_KEY");
var jwtIssuer = Env.GetString("JWT_ISSUER", "devicemanager-api");
var jwtAudience = Env.GetString("JWT_AUDIENCE", "devicemanager-frontend");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromSeconds(30)   // Tolerér små ur-forskelle
        };
    });
builder.Services.AddAuthorization(options => options.AddAuthPolicies());

// Rate limiting — max loginforsøg pr. IP (se Configuration/RateLimiting.cs)
builder.Services.AddRateLimitPolicies();

// Forwarded headers — bag Traefik er RemoteIpAddress Traefiks egen IP.
// X-Forwarded-For giver den rigtige klient-IP (bruges af rate limiting og logs).
// ForwardLimit = 1: kun den IP som Traefik selv tilføjede — en klient kan ikke snyde
// med sin egen header. KnownProxies ryddes, fordi Traefiks container-IP ikke er fast;
// API-containeren er kun tilgængelig via Traefik (ingen åbne porte i compose).
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// ═════════════════════════════════════════════════════════
// AUTH SERVICE — login, JWT, refresh-tokens
// ═════════════════════════════════════════════════════════
builder.Services.AddScoped<IAuthService>(sp =>
    new AuthService(
        sp.GetRequiredService<IUserRepository>(),
        sp.GetRequiredService<IRefreshTokenRepository>(),
        sp.GetRequiredService<IRoleRepository>(),
        jwtKey, jwtIssuer, jwtAudience,
        Env.GetInt("JWT_EXPIRES_MINUTES", 8),
        Env.GetInt("JWT_REFRESH_DAYS", 7)));

// JSON — undgå cirkulære referencer ved serialisering af navigation properties
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    options.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

// OpenAPI / Swagger
builder.Services.AddOpenApi(options =>
{
    // Security-schemes så Scalar/Swagger-UI kan teste med API-nøgle ELLER JWT
    options.AddDocumentTransformer((document, context, ct) =>
    {
        // Overskriv server-URL så Scalar bruger den korrekte eksterne URL.
        // Bag Traefik kører APIen internt på http://+:5207, men udefra er den
        // kun tilgængelig på https://api.slottetsql.duckdns.org. Uden dette
        // ville Scalar prøve at sende til http:// og browseren blokerer (mixed content).
        var publicUrl = Env.GetString("PUBLIC_API_URL", "https://api.slottetsql.duckdns.org");
        document.Servers = new List<Microsoft.OpenApi.Models.OpenApiServer>
        {
            new() { Url = publicUrl, Description = "Public API (via Traefik + Let's Encrypt)" }
        };

        document.Components ??= new();
        document.Components.SecuritySchemes = new Dictionary<string, Microsoft.OpenApi.Models.OpenApiSecurityScheme>
        {
            ["ApiKey"] = new()
            {
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Name = "X-API-Key",
                Description = "API-nøgle (tbx_...) — machine-to-machine"
            },
            ["Bearer"] = new()
            {
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT fra POST /api/v1/auth/login — bruger-login"
            }
        };

        // Anvend globalt (offentlige endpoints som /health ignorerer det)
        document.SecurityRequirements.Add(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            }] = Array.Empty<string>()
        });
        document.SecurityRequirements.Add(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            }] = Array.Empty<string>()
        });

        return Task.CompletedTask;
    });
});

// CORS — tillad Vue frontend (development + production) + Capacitor iOS/Android-app
// CORS_ORIGINS i .env: kommasepareret liste af tilladte origins.
// Default: Vite dev + Capacitor native-apps (ios/android bruger disse origins).
// Tilføj fx http://localhost:3000, http://192.168.0.42:5173 hvis teamet kører derfra.
var corsOrigins = Env.GetString("CORS_ORIGINS",
    "http://localhost:5173,http://localhost:5174,capacitor://localhost,ionic://localhost")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy("VueApp", policy =>
    {
        policy.WithOrigins(corsOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();  // kræves for HttpOnly refresh-cookie
    });
});

var app = builder.Build();

// Rigtig klient-IP fra Traefik — SKAL køre først, før noget læser RemoteIpAddress
app.UseForwardedHeaders();

// UseAuthentication/UseAuthorization SKAL køre tidligt — ellers evaluerer
// AuthorizationMiddleware (auto-placeret efter UseRouting) context.User før JWT er læst
app.UseAuthentication();
app.UseAuthorization();

// ═══════════════════════════════════════════════════════════
// MIDDLEWARE PIPELINE
// ═══════════════════════════════════════════════════════════

// Global error handling (først i pipeline)
app.UseMiddleware<ErrorHandlerMiddleware>();

// CORS — SKAL køre FØR ApiKeyMiddleware, så browser-preflight (OPTIONS)
// får de rigtige access-control-headers uden at blive blokeret af auth-check.
// UseCors håndterer OPTIONS-anmodninger automatisk og kortslutter pipeline.
app.UseCors("VueApp");

// Rate limiting — efter CORS, så en 429 også har CORS-headers og browseren kan læse fejlen
app.UseRateLimiter();

// API-nøgle-auth + audit logging — køres efter CORS så preflight slipper igennem.
// AUTH_ENABLED=false i .env slår begge fra (kun til lokal udvikling uden login/API-nøgle).
if (Env.GetBool("AUTH_ENABLED", true))
{
    app.UseMiddleware<ApiKeyMiddleware>();
    app.UseMiddleware<RequestLoggingMiddleware>();
}

// OpenAPI-spec + Scalar API-docs — tilgængelig i dev OG prod (I vil bruge den til
// projekterne, så API-docs skal kunne ses live, ikke kun lokalt).
// Brug miljøvariablen ENABLE_API_DOCS=false til at slå fra i rigtig prod.
if (app.Environment.IsDevelopment() || Env.GetString("ENABLE_API_DOCS", "true") != "false")
{
    app.MapOpenApi();

    // Scalar — interaktiv API-docs-ui (erstatter Swagger UI):
    // Understøtter både X-API-Key og Bearer/JWT direkte i browseren,
    // så man kan teste alle endpoints fra UI-et.
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Device Manager API v1")
            .WithTheme(ScalarTheme.Purple);
    });
}

// HTTPS redirect — bag Traefik er requestet allerede HTTPS, så dette bliver no-op i prod.
// Aktiv i dev når man kører uden proxy.
if (!app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

// ═══════════════════════════════════════════════════════════
// ENDPOINTS — Minimal API
// ═══════════════════════════════════════════════════════════

app.MapAuthEndpoints();
app.MapDeviceEndpoints();
app.MapEmployeeEndpoints();
app.MapQrCodeEndpoints();
app.MapApiKeyEndpoints();
app.MapSettingEndpoints();
app.MapRoleEndpoints();
app.MapAllLookupEndpoints();
app.MapSyncEndpoints();
app.MapReportEndpoints();
app.MapAiEndpoints();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }))
   .WithTags("Health")
   .WithOpenApi();

app.Run();
