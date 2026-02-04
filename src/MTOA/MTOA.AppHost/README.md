# MTOA.AppHost

.NET Aspire orchestration host for the Multi-Tenancy Orchestration Application.

## Overview

MTOA.AppHost is the entry point for running the MTOA application using .NET Aspire. It configures and coordinates the distributed application components, managing service discovery, health checks, and resource dependencies.

## Purpose

This project serves as the orchestrator that:
- Configures the LinkGenerator web UI and API services
- Manages database connection references
- Sets up service endpoints with proper ports
- Implements health monitoring
- Provides service discovery and inter-service communication
- Offers a unified dashboard for development and monitoring

## Key Files

### AppHost.cs
The main orchestration configuration file that:
- Creates the distributed application builder
- Configures database connection string reference (`MtoaDb`)
- Sets up the LinkGenerator API with HTTPS endpoint on port 54433
- Configures the LinkGenerator Web UI with HTTPS endpoint on port 7266
- Establishes service dependencies (Web UI waits for API)
- Implements health check endpoints

### appsettings.json
Contains connection strings and configuration:
- `Data__ConnectionString`: SQL Server connection string for the MtoaDb database

### appsettings.Development.json
Development-specific settings and overrides

## Service Configuration

### LinkGenerator API
- **Project Reference**: `MTOA.LinkGenerator.Api`
- **HTTPS Port**: 54433
- **Health Check**: `/health` endpoint
- **Dependencies**: MtoaDb connection
- **Display**: "Link Generator API"

### LinkGenerator Web UI
- **Project Reference**: `MTOA.LinkGenerator`
- **HTTPS Port**: 7266
- **Health Check**: `/health` endpoint
- **Dependencies**: MtoaDb connection, LinkGenerator API
- **Display**: "Link Generator Web UI"
- **Startup**: Waits for API to be available

## Running the Application

### Prerequisites
- .NET 10.0 SDK or later
- SQL Server (local or Azure SQL)
- Azure OpenAI service (for AI features)
- .NET Aspire workload installed

### Install .NET Aspire Workload
```bash
dotnet workload install aspire
```

### Start the Application
```bash
cd src/MTOA
dotnet run --project MTOA.AppHost
```

### Access the Dashboard
After starting, the Aspire dashboard will open automatically at:
- **Dashboard URL**: https://localhost:17XXX (port varies)

The dashboard provides:
- Real-time service status
- Health check monitoring
- Logs from all services
- Metrics and traces
- Resource management
- Service endpoints

## Configuration

### Connection Strings
Configure in `appsettings.json` or via user secrets:
```json
{
  "ConnectionStrings": {
    "Data__ConnectionString": "Server=localhost;Database=MtoaDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### Using User Secrets (Recommended)
```bash
cd MTOA.AppHost
dotnet user-secrets set "ConnectionStrings:Data__ConnectionString" "your-connection-string"
```

## Features

### Service Discovery
- Automatic service registration and discovery
- Services can reference each other by name
- No need for hardcoded URLs in development

### Health Monitoring
- Continuous health checks on both services
- Visual health status in dashboard
- Automatic restart on failure (configurable)

### Observability
- OpenTelemetry integration
- Distributed tracing across services
- Metrics collection
- Structured logging
- Dashboard visualization

### Resource Management
- Database connection string management
- Environment variable injection
- Secret management support

## Development Workflow

1. **Start the AppHost**:
   ```bash
   dotnet run --project MTOA.AppHost
   ```

2. **Access Services**:
   - Web UI: https://localhost:7266
   - API: https://localhost:54433
   - Dashboard: Opens automatically

3. **Monitor in Dashboard**:
   - View logs from all services
   - Check health status
   - Inspect traces and metrics
   - View service dependencies

4. **Make Changes**:
   - Edit code in LinkGenerator or LinkGenerator.Api
   - Services will hot reload (when supported)
   - View updated logs in dashboard

## Project Dependencies

```xml
<PackageReference Include="Aspire.Hosting.AppHost" />
```

## Architecture

```mermaid
graph TB
    subgraph "MTOA.AppHost Orchestration"
        AppHost[AppHost<br/>Program.cs]
        
        AppHost --> DBRef[Database Reference<br/>MtoaDb Connection]
        AppHost --> APIService[API Service<br/>Port 54433]
        AppHost --> WebService[Web Service<br/>Port 7266]
    end
    
    subgraph "API Service Components"
        APIService --> APIProject[MTOA.LinkGenerator.Api]
        APIProject --> SQLAccess1[MTOA.Data.SQL]
        APIProject --> AIAccess[MTOA.Data.AI]
        APIProject --> APIHealth[/health endpoint]
    end
    
    subgraph "Web Service Components"
        WebService --> WebProject[MTOA.LinkGenerator]
        WebProject --> SQLAccess2[MTOA.Data.SQL]
        WebProject --> WebHealth[/health endpoint]
        WebService -.waits for.-> APIService
    end
    
    subgraph "External Resources"
        DBRef --> SQLServer[(SQL Server<br/>MtoaDb)]
        SQLAccess1 --> SQLServer
        SQLAccess2 --> SQLServer
        AIAccess --> AzureOpenAI[Azure OpenAI]
    end
    
    subgraph "Aspire Dashboard"
        Dashboard[Aspire Dashboard<br/>Port 17XXX]
        Dashboard -.monitors.-> APIService
        Dashboard -.monitors.-> WebService
        Dashboard -.monitors.-> DBRef
    end
    
    style AppHost fill:#e1f5ff
    style APIService fill:#ffe1e1
    style WebService fill:#e1ffe1
    style Dashboard fill:#f5e1ff
```

```
MTOA.AppHost
    ├─> Database Connection (MtoaDb)
    ├─> MTOA.LinkGenerator.Api
    │   └─> References: MtoaDb
    └─> MTOA.LinkGenerator
        ├─> References: MtoaDb
        └─> References: LinkGenerator API
        └─> Waits for: LinkGenerator API
```

## Service Dependencies

The orchestration ensures:
1. Database connection is available to both services
2. API service starts before the Web UI
3. Web UI waits for API to be healthy before accepting requests
4. Health checks verify service availability

## Deployment

### Local Development
Use `dotnet run` as shown above - this is the primary development mode.

### Azure Deployment
The AppHost can generate deployment manifests for Azure:
```bash
dotnet run --publisher manifest --output-path ../manifest.json
```

This generates an Azure Container Apps deployment manifest.

### Production Considerations
- Replace AppHost with proper orchestration (Kubernetes, Container Apps)
- Use managed connection strings (Azure App Configuration)
- Implement proper secrets management (Azure Key Vault)
- Configure auto-scaling policies
- Set up monitoring and alerting

## Troubleshooting

### Port Conflicts
If ports 7266 or 54433 are in use:
1. Close applications using those ports
2. Or modify the port configuration in AppHost.cs

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database exists (run initialization scripts from `/infra/sql/`)

### Service Won't Start
- Check the dashboard for error messages
- View service logs in the dashboard
- Verify all project dependencies are restored
- Ensure .NET 10.0 SDK is installed

### API Not Available to Web UI
- Check API health endpoint: https://localhost:54433/health
- View API logs in dashboard
- Verify Azure OpenAI configuration in API project

## Related Documentation
- [Source Code README](../README.md)
- [LinkGenerator Web UI](../MTOA.LinkGenerator/README.md)
- [LinkGenerator API](../MTOA.LinkGenerator.Api/README.md)
- [Infrastructure README](../../../infra/README.md)

## Microsoft Documentation Resources

### .NET Aspire
- [.NET Aspire overview](https://learn.microsoft.com/dotnet/aspire/get-started/aspire-overview)
- [.NET Aspire orchestration (AppHost)](https://learn.microsoft.com/dotnet/aspire/fundamentals/app-host-overview)
- [Build your first .NET Aspire app](https://learn.microsoft.com/dotnet/aspire/get-started/build-your-first-aspire-app)
- [.NET Aspire setup and tooling](https://learn.microsoft.com/dotnet/aspire/fundamentals/setup-tooling)
- [Service discovery in .NET Aspire](https://learn.microsoft.com/dotnet/aspire/service-discovery/overview)
- [.NET Aspire dashboard](https://learn.microsoft.com/dotnet/aspire/fundamentals/dashboard)

### Distributed Applications
- [Building cloud-native apps with .NET Aspire](https://learn.microsoft.com/dotnet/aspire/get-started/aspire-overview)
- [Service defaults in .NET Aspire](https://learn.microsoft.com/dotnet/aspire/fundamentals/service-defaults)
- [Health checks in .NET Aspire](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks)

### Deployment
- [Deploy .NET Aspire apps to Azure Container Apps](https://learn.microsoft.com/dotnet/aspire/deployment/azure/aca-deployment)
- [Azure Container Apps overview](https://learn.microsoft.com/azure/container-apps/overview)

## Additional Resources
- [.NET Aspire documentation](https://learn.microsoft.com/dotnet/aspire/)
- [Distributed Application](https://learn.microsoft.com/dotnet/aspire/fundamentals/app-host-overview)
