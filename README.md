# Device Manager

> 4. semester eksamensprojekt — BSS IT-enhedsadministration

API til styring af IT-enheder med bruger-login (JWT), API-nøgler og simuleret Intune/Azure AD-sync.

## Arkitektur

Clean Architecture med **Minimal API** i ASP.NET Core 9:

```
DeviceManager.Api              → Endpoints, Middleware, Configuration
DeviceManager.Core             → Entities, Interfaces, Exceptions
DeviceManager.Infrastructure   → Repositories, Services, EF DbContext, Migrations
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

- **Core** har ingen afhængigheder (inderst i løget)
- **Infrastructure** implementerer Core's interfaces
- **Api** registrerer implementeringer i DI-containeren (`Program.cs`)

## Data-model

**`devices` er hovedtabel** (normaliseret) — den gamle fladviste `itreg`-tabel er udfaset:

```
devices ─┬─ categories (FK, SET NULL)        → enhedskategori
         ├─ operating_systems (FK, SET NULL) → OS
         ├─ it_departments (FK, SET NULL)    → IT-afdeling
         ├─ device_users (CASCADE)           → bruger-tildelinger (auid + departments-FK)
         └─ device_status_logs (CASCADE)     → statushistorik (statuses-FK, RESTRICT)

roles (fælles) ─┬─ users          → login-konti (PBKDF2-hashed passwords)
                └─ api_keys       → maskine-nøgler (SHA-256-hash)

users ── refresh_tokens (CASCADE)  → session-fornyelse (rotations-kæde)
api_keys ── api_request_log (SET NULL) → audit-log
```

Se `docs/diagrams/er-diagram.md` for det fulde ER-diagram.

## Auth — to metoder (fælles rollesystem)

| | JWT (bruger-login) | API-nøgle (maskine) |
|---|---|---|
| Udstedes | `POST /api/v1/auth/login` | `POST /api/v1/apikeys` (admin) |
| Header | `Authorization: Bearer <jwt>` | `X-API-Key: tbx_...` |
| Udløb | Access 8 min + refresh 7 d (HttpOnly-cookie, rotation) | Valgfri `expiresAt` |
| Hash | PBKDF2 (100k iter) for passwords | SHA-256 for nøgler |
| Roller | admin, manager, viewer (samme tabel) | admin, manager, viewer |

Alle `RequireAuthorization`-endpoints accepterer **begge** metoder.

## Endpoints

**Auth (offentlige):** `POST /auth/login`, `POST /auth/refresh`, `POST /auth/logout`

**Beskyttede:** `GET /auth/me` — aktuelle brugerens profil

**Users (admin):** `GET|POST /users`, `GET|DELETE /users/{id}`, `PATCH /users/{id}/role`, `PATCH /users/{id}/password`

**Devices:** `GET /devices` (pagineret + `?search=`), `GET /devices/{id}`, `GET /devices/serial/{sn}`, `GET /devices/hostname/{hn}`, `GET /devices/status/{status}`, `GET /devices/department/{dept}`, `GET /devices/auid/{auid}`, `GET /devices/{id}/users`, `GET /devices/{id}/statuslogs`, `GET /devices/stats`, `POST|PUT|DELETE /devices/…`, `PATCH /devices/{id}/status` (tilføjer til statushistorik)

**API-nøgler (admin):** `GET|POST /apikeys`, `GET /apikeys/{id}`, `POST /apikeys/{id}/rotate`, `DELETE /apikeys/{id}`

**Lookups (CRUD):** `/categories`, `/operatingsystems`, `/departments`, `/itdepartments`, `/statuses`

**Roles:** `GET /roles`, `GET /roles/{id}`, `GET /roles/name/{name}`

**Settings:** `GET /settings`, `GET|PUT|DELETE /settings/{key}`, `POST /settings` (upsert)

**Sync (simuleret):** `GET /sync/intune/serial/{sn}`, `POST /sync/intune/all`, `GET /sync/azure/serial/{sn}`, `POST /sync/azure/all`

**Health (offentlig):** `GET /health`

## API-docs (Scalar)

I development: **`http://localhost:5207/scalar/v1`**

Interaktiv test-UI med auth-selector — indsæt API-nøgle eller Bearer-token og test alle endpoints direkte i browseren. Rå OpenAPI-spec: `/openapi/v1.json`.

## Kom i gang

### Forudsætninger
- .NET 9 SDK (`dotnet-ef` tool: `dotnet tool install -g dotnet-ef`)
- MySQL / MariaDB

### Opsætning

```bash
# Klon repo
git clone https://github.com/gzmester/Device-manager.git
cd Device-manager

# Konfigurer .env (kopiér .env.example)
cp .env.example .env
# Udfyld: DB_SERVER, DB_PORT, DB_NAME, DB_USER, DB_PASSWORD, JWT_KEY

# Anvend EF-migrationer
dotnet ef database update \
  --project src/DeviceManager.Infrastructure \
  --startup-project src/DeviceManager.Api

# Kør API
dotnet run --project src/DeviceManager.Api
# → http://localhost:5207 ( Swagger: /scalar/v1 )
```

### Seed-brugere

Ved første login (tabellen `users` er tom) oprettes konti via `POST /api/v1/users` — men kræver en admin-API-nøgle først (`INSERT INTO api_keys` med SHA-256-hash, se AuthService for formatet).

## Miljøvariabler (.env)

| Variabel | Beskrivelse |
|---|---|
| `DB_SERVER`, `DB_PORT`, `DB_NAME` | MySQL-server (obs: remote-port kan afvige fra 3306) |
| `DB_USER`, `DB_PASSWORD` | DB-login (aldrig i git) |
| `JWT_KEY` | Signerings-nøgle, min. 32 tegn |
| `JWT_ISSUER`, `JWT_AUDIENCE` | Token-issuer/-audience |
| `JWT_EXPIRES_MINUTES`, `JWT_REFRESH_DAYS` | Token-udløb |

## Migrations

```bash
dotnet ef migrations add <Navn> \
  --project src/DeviceManager.Infrastructure \
  --startup-project src/DeviceManager.Api \
  -o Data/Migrations

dotnet ef database update \
  --project src/DeviceManager.Infrastructure \
  --startup-project src/DeviceManager.Api
```

⚠️ Obs: EF læser migrationshistorik fra `__EFMigrationsHistory` (kamelCase) — MySQL med `lower_case_table_names=0` er case-sensitiv.

## Frontend

Vue 3-app i `device-manager-app/` (Vite): se egen `README` og `package.json`.

```bash
cd device-manager-app
npm install
npm run dev   # http://localhost:5173
```

API'et tillader CORS fra `http://localhost:5173`.