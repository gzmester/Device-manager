# Komponentdiagram - Device Manager

> Viser interne komponenter, deres ansvarsområder og afhængigheder

```mermaid
graph LR
    %% ═══════════════════════════════════════════════════════════
    %% PRESENTATION LAYER
    %% ═══════════════════════════════════════════════════════════
    subgraph Presentation["🎨 Presentation Layer"]
        REST["REST API Endpoints<br/>(FastAPI / Flask)"]
        WebUI["Web UI<br/>(Dashboard / Søgning)"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% MIDDLEWARE LAYER
    %% ═══════════════════════════════════════════════════════════
    subgraph Middleware["⚙️ Middleware Layer"]
        APIKeyAuth["API Key Auth<br/>(tbx_... prefix → hash lookup)"]
        RoleGuard["Role Guard<br/>(admin / manager / viewer)"]
        RateLimit["Rate Limiter<br/>(per API-nøgle)"]
        RequestLog["Request Logger<br/>(method, path, status, time)"]
        ErrorHandler["Error Handler<br/>(standardiseret fejlformat)"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% BUSINESS LOGIC LAYER
    %% ═══════════════════════════════════════════════════════════
    subgraph BusinessLogic["🧠 Business Logic Layer"]
        DeviceService["Device Service<br/>(itreg CRUD + søgning)"]
        IntuneSync["Intune Sync Service<br/>(hent/opdater fra Intune)"]
        AzureSync["Azure AD Sync Service<br/>(hent/opdater fra Azure)"]
        EnrichmentService["Enrichment Service<br/>(sammenflet itreg + Intune + Azure)"]
        ReportService["Report Service<br/>(statistik, compliance, export)"]
        APIKeyService["API Key Service<br/>(opret, roter, deaktiver)"]
        SettingsService["Settings Service<br/>(CRUD konfiguration)"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% DATA ACCESS LAYER
    %% ═══════════════════════════════════════════════════════════
    subgraph DataAccess["💾 Data Access Layer"]
        ItregRepo["itreg Repository<br/>(SQLAlchemy / ORM)"]
        RoleRepo["Role Repository"]
        APIKeyRepo["API Key Repository"]
        LogRepo["Request Log Repository"]
        SettingsRepo["Settings Repository"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% EXTERNAL INTEGRATION LAYER
    %% ═══════════════════════════════════════════════════════════
    subgraph External["☁️ External Integration Layer"]
        MSGraphClient["MS Graph Client<br/>(OAuth2 token management)"]
        TokenCache["Token Cache<br/>(access_token + refresh)"]
        IntuneAdapter["Intune Adapter<br/>(GET /devices/serial/{sn})"]
        AzureAdapter["Azure AD Adapter<br/>(GET /devices/{id})"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% DATABASE
    %% ═══════════════════════════════════════════════════════════
    subgraph DB["🗄️ Database"]
        MySQL["MySQL / MariaDB"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% FLOW
    %% ═══════════════════════════════════════════════════════════
    REST --> APIKeyAuth
    WebUI --> APIKeyAuth
    APIKeyAuth --> RoleGuard
    RoleGuard --> RateLimit
    RateLimit --> RequestLog
    RequestLog --> ErrorHandler

    ErrorHandler --> DeviceService
    ErrorHandler --> IntuneSync
    ErrorHandler --> AzureSync
    ErrorHandler --> ReportService
    ErrorHandler --> APIKeyService
    ErrorHandler --> SettingsService

    DeviceService --> EnrichmentService
    IntuneSync --> EnrichmentService
    AzureSync --> EnrichmentService

    DeviceService --> ItregRepo
    APIKeyService --> APIKeyRepo
    APIKeyService --> RoleRepo
    SettingsService --> SettingsRepo
    RequestLog --> LogRepo

    IntuneSync --> IntuneAdapter
    AzureSync --> AzureAdapter
    IntuneAdapter --> MSGraphClient
    AzureAdapter --> MSGraphClient
    MSGraphClient --> TokenCache

    ItregRepo --> MySQL
    RoleRepo --> MySQL
    APIKeyRepo --> MySQL
    LogRepo --> MySQL
    SettingsRepo --> MySQL

    %% ═══════════════════════════════════════════════════════════
    %% STYLING
    %% ═══════════════════════════════════════════════════════════
    style Presentation fill:#e3f2fd,stroke:#1565c0,stroke-width:2px
    style Middleware fill:#fff3e0,stroke:#ef6c00,stroke-width:2px
    style BusinessLogic fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px
    style DataAccess fill:#fce4ec,stroke:#c62828,stroke-width:2px
    style External fill:#f3e5f5,stroke:#7b1fa2,stroke-width:2px
    style DB fill:#efebe9,stroke:#4e342e,stroke-width:2px
```

## Lagforklaring

| Lag | Ansvar |
|-----|---------|
| **Presentation** | REST API endpoints og evt. web-dashboard |
| **Middleware** | Autentifikation (API-nøgler), autorisation (roller), rate-limiting, logging, fejlhåndtering |
| **Business Logic** | Kerneforretningslogik: enhedshåndtering, Intune/Azure sync, data-berigelse, rapporter, API-nøgle-admin |
| **Data Access** | Repository-pattern for databaseoperationer (CRUD per entitet) |
| **External Integration** | Microsoft Graph API klient med OAuth2 token-håndtering og caching |
| **Database** | MySQL/MariaDB med itreg, roles, api_keys, api_request_log, settings |