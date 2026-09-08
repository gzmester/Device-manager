# Deployment Diagram - Device Manager

> Viser infrastruktur, netværk og deployment-arkitektur

```mermaid
graph TB
    %% ═══════════════════════════════════════════════════════════
    %% EKSTERNE BRUGERE
    %% ═══════════════════════════════════════════════════════════
    subgraph EksterneBrugere["👤 Eksterne Brugere"]
        Admin["Admin-bruger<br/>(AUID + API-nøgle)"]
        Manager["Manager-bruger<br/>(AUID + API-nøgle)"]
        Viewer["Viewer-bruger<br/>(AUID + API-nøgle)"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% INTERNET / NETVÆRK
    %% ═══════════════════════════════════════════════════════════
    subgraph Netværk["🌐 Netværk"]
        ReverseProxy["Reverse Proxy<br/>(Nginx / Apache)"]
        Firewall["🔒 Firewall / WAF"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% APPLICATION SERVER
    %% ═══════════════════════════════════════════════════════════
    subgraph AppServer["🖥️ Application Server (XAMPP / Docker)"]
        API["Device Manager API<br/>(Python / FastAPI / Flask)"]
        Auth["Auth Middleware<br/>(API-nøgle validering<br/>+ Rolle-tjek)"]
        Router["API Router<br/>(/api/v1/...)"]
        ItregService["itreg Service<br/>(CRUD enhedsdata)"]
        IntuneService["Intune Service<br/>(MS Graph API proxy)"]
        AzureService["Azure AD Service<br/>(MS Graph API proxy)"]
        SettingsService["Settings Service<br/>(Konfiguration)"]
        AuditService["Audit Service<br/>(Request logging)"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% DATABASE
    %% ═══════════════════════════════════════════════════════════
    subgraph Database["💾 Database Server"]
        MySQL["MySQL / MariaDB<br/>(XAMPP)"]
        TableItreg["itreg<br/>(Enhedsregistrering)"]
        TableRoles["roles<br/>(Brugerroller)"]
        TableApiKeys["api_keys<br/>(API-nøgler)"]
        TableLog["api_request_log<br/>(Audit log)"]
        TableSettings["settings<br/>(Konfiguration)"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% EKSTERNE API'ER (Microsoft)
    %% ═══════════════════════════════════════════════════════════
    subgraph Microsoft["☁️ Microsoft Cloud"]
        MSGraph["Microsoft Graph API"]
        IntuneAPI["Intune API<br/>(Managed Devices)"]
        AzureADAPI["Azure AD API<br/>(Device Registrations)"]
        EntraID["Microsoft Entra ID<br/>(OAuth2 / App Registration)"]
    end

    %% ═══════════════════════════════════════════════════════════
    %% FLOW: BRUGERE → API
    %% ═══════════════════════════════════════════════════════════
    Admin --> Firewall
    Manager --> Firewall
    Viewer --> Firewall
    Firewall --> ReverseProxy
    ReverseProxy --> Auth
    Auth --> Router
    Router --> ItregService
    Router --> IntuneService
    Router --> AzureService
    Router --> SettingsService
    Auth --> AuditService

    %% ═══════════════════════════════════════════════════════════
    %% FLOW: SERVICES → DATABASE
    %% ═══════════════════════════════════════════════════════════
    ItregService --> MySQL
    SettingsService --> MySQL
    AuditService --> MySQL
    Auth --> MySQL

    MySQL --- TableItreg
    MySQL --- TableRoles
    MySQL --- TableApiKeys
    MySQL --- TableLog
    MySQL --- TableSettings

    %% ═══════════════════════════════════════════════════════════
    %% FLOW: SERVICES → MICROSOFT
    %% ═══════════════════════════════════════════════════════════
    IntuneService --> MSGraph
    AzureService --> MSGraph
    MSGraph --> IntuneAPI
    MSGraph --> AzureADAPI
    MSGraph --> EntraID

    %% ═══════════════════════════════════════════════════════════
    %% STYLING
    %% ═══════════════════════════════════════════════════════════
    style EksterneBrugere fill:#e1f5fe,stroke:#0288d1,stroke-width:2px
    style Netværk fill:#fff3e0,stroke:#ef6c00,stroke-width:2px
    style AppServer fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px
    style Database fill:#fce4ec,stroke:#c62828,stroke-width:2px
    style Microsoft fill:#e3f2fd,stroke:#1565c0,stroke-width:2px
    style Firewall fill:#ffebee,stroke:#c62828,stroke-width:2px
    style Auth fill:#fff9c4,stroke:#f9a825,stroke-width:2px
```

## Komponentforklaring

| Komponent | Beskrivelse |
|-----------|-------------|
| **Reverse Proxy** | Nginx/Apache der håndterer TLS-terminering og routing |
| **Firewall / WAF** | Netværkssikkerhed og rate-limiting |
| **Auth Middleware** | Validerer API-nøgler (SHA-256 hash) og tjekker rolle-permissions |
| **API Router** | Fordeler requests til relevante services |
| **itreg Service** | CRUD-operationer på enhedsregistrering |
| **Intune Service** | Proxy for Microsoft Intune API-kald |
| **Azure AD Service** | Proxy for Azure AD API-kald |
| **Settings Service** | Håndterer systemkonfiguration |
| **Audit Service** | Logger alle API-requests med response time, IP, etc. |
| **MySQL** | Primær database med itreg, roles, api_keys, api_request_log, settings |
| **MS Graph API** | Microsofts unified API for Intune + Azure AD |
| **Entra ID** | OAuth2 authentication for app-til-API adgang |