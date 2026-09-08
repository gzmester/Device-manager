# Device Manager

> 4. semester eksamensprojekt — IT-enhedsregistreringssystem med Clean Architecture

## Arkitektur

Projektet følger **Clean Architecture** med **Minimal API** i ASP.NET Core 9:

```
DeviceManager.Api              → Endpoints, Middleware, Configuration
DeviceManager.Core             → Entities, Interfaces, Enums, Exceptions, Value Objects
DeviceManager.Infrastructure   → Repositories, Services, DbContext, External Clients
DeviceManager.Tests            → Unit Tests, Integration Tests
```

### Afhængighedsretning (Dependency Inversion)

```mermaid
graph TB
    API["Api<br/>Endpoints + Middleware"]
    CORE["Core<br/>Entities + Interfaces"]
    INF["Infrastructure<br/>Repositories + Services"]
    
    API -->|refererer| CORE
    API -->|refererer| INF
    INF -->|implementerer| CORE
    
    style CORE fill:#4CAF50,color:white
    style API fill:#2196F3,color:white
    style INF fill:#FF9800,color:white
```

- **Core** har **ingen** afhængigheder (inderst i løget)
- **Infrastructure** implementerer Core's interfaces
- **Api** registrerer implementeringer i DI-containeren (`Program.cs`)

## Projektstruktur

```
src/
├── DeviceManager.Api/
│   ├── Configuration/          # DI-registrering (ServiceCollectionExtensions)
│   ├── Endpoints/              # Minimal API endpoints
│   │   ├── DeviceEndpoints.cs  # CRUD for itreg-enheder
│   │   ├── ApiKeyEndpoints.cs  # API-nøgle administration
│   │   └── SettingEndpoints.cs # Systemkonfiguration
│   ├── Middleware/              # API-nøgle auth, audit logging, error handling
│   ├── Program.cs              # Startup + DI-registrering
│   └── appsettings.json        # Konfiguration
│
├── DeviceManager.Core/
│   ├── Entities/               # Itreg, Role, ApiKey, ApiRequestLog, Setting
│   ├── Enums/                  # DeviceStatus, DeviceCategory, RoleType
│   ├── Exceptions/             # NotFoundException, ValidationException, UnauthorizedException
│   ├── Interfaces/
│   │   ├── Repositories/       # IRepository<T>, IItregRepository, IApiKeyRepository, etc.
│   │   └── Services/            # IDeviceService, IApiKeyService, IIntuneSyncService, etc.
│   └── ValueObjects/           # PagedResult<T>
│
└── DeviceManager.Infrastructure/
    ├── Data/                    # AppDbContext (EF Core)
    ├── Repositories/            # Repository<T>, ItregRepository, ApiKeyRepository, etc.
    ├── Services/                # DeviceService, ApiKeyService, IntuneSyncService, etc.
    └── ExternalClients/         # MsGraphClient (TODO)
```

## Kom i gang

### Forudsætninger
- .NET 9 SDK
- MySQL / MariaDB

### Opsætning

```bash
# Klon repo
git clone https://github.com/gzmester/Device-manager.git
cd Device-manager

# Konfigurer connection string i appsettings.json

# Kør migrationer (når database er opsat)
dotnet ef database update --project src/DeviceManager.Infrastructure --startup-project src/DeviceManager.Api

# Kør API
dotnet run --project src/DeviceManager.Api
```

### Swagger
I development mode: `https://localhost:5001/swagger`

## API Endpoints

| Endpoint | Metode | Beskrivelse |
|---|---|---|
| `/api/v1/devices` | GET | Søg i enheder |
| `/api/v1/devices/{id}` | GET | Hent enhed via ID |
| `/api/v1/devices/serial/{sn}` | GET | Hent enhed via serienummer |
| `/api/v1/devices/hostname/{hn}` | GET | Hent enhed via hostname |
| `/api/v1/devices` | POST | Opret ny enhed |
| `/api/v1/devices/{id}` | PUT | Opdater enhed |
| `/api/v1/devices/{id}/status` | PATCH | Opdater enhedsstatus |
| `/api/v1/devices/{id}` | DELETE | Slet enhed |
| `/api/v1/apikeys` | GET/POST | API-nøgle administration |
| `/api/v1/settings` | GET/PUT | Systemkonfiguration |
| `/health` | GET | Health check |

## Auth

Alle endpoints (undtagen `/swagger`, `/openapi`, `/health`) kræver API-nøgle i header:
```
X-API-Key: tbx_xxxxxxxxxxxxxxxxxxxx
```
