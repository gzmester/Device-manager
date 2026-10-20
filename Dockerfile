# ═══════════════════════════════════════════════════════════
# Device Manager API — multi-stage Docker build
# ═══════════════════════════════════════════════════════════
# Builder-stage bruger .NET 9 SDK til at restore+build+publish.
# Runtime-stage er den slanke ASP.NET 9 base-image (~80MB).
# Secrets læses fra .env (via DotNetEnv) — INGEN hardcodet kode i image.
# ═══════════════════════════════════════════════════════════

# ── Builder-stage ─────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Kopiér csproj-filer først — udnytter Docker's layer-cache
COPY src/DeviceManager.Core/DeviceManager.Core.csproj ./DeviceManager.Core/
COPY src/DeviceManager.Infrastructure/DeviceManager.Infrastructure.csproj ./DeviceManager.Infrastructure/
COPY src/DeviceManager.Api/DeviceManager.Api.csproj ./DeviceManager.Api/
COPY DeviceManager.sln ./

RUN dotnet restore DeviceManager.sln

# Kopiér resten af kildekoden og publish
COPY src/ ./src/
RUN dotnet publish src/DeviceManager.Api/DeviceManager.Api.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ── Runtime-stage ─────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# OpenAPI/Scalar + HTTP-port
EXPOSE 5207
ENV ASPNETCORE_URLS=http://+:5207
ENV ASPNETCORE_ENVIRONMENT=Production

# Kopiér publish-output
COPY --from=build /app/publish ./

# .env indsættes via volume i docker-compose — secret er ikke i image
ENTRYPOINT ["dotnet", "DeviceManager.Api.dll"]