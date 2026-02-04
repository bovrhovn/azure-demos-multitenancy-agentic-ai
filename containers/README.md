# Containers

This directory contains Docker files and related configurations for creating container images for the MTOA (Multi-Tenancy Orchestration Application).

## Purpose

The containers folder stores Dockerfiles needed to build and manage Docker images for the various components of the MTOA multi-tenancy demo project.

## Container Images

This directory contains two Dockerfile configurations:

### 1. ApiImage (Dockerfile)
**Purpose**: Containerizes the MTOA.LinkGenerator.Api REST API service

**What it does**:
- Provides AI-powered link recommendations using Azure OpenAI
- Exposes REST API endpoints for link and group management
- Implements background job processing with Hangfire
- Includes search and data generation capabilities

**Base Images**:
- Runtime: `mcr.microsoft.com/dotnet/aspnet:10.0`
- Build: `mcr.microsoft.com/dotnet/sdk:10.0`

**Exposed Ports**:
- 8080 (HTTP)
- 8081 (HTTPS)

**Entry Point**: `dotnet MTOA.LinkGenerator.Api.dll`

**Project Dependencies**:
- MTOA.LinkGenerator.Api (main entry point)
- MTOA.ServiceDefaults (service configuration)
- MTOA.Data.SQL (SQL Server data access)
- MTOA.Data.AI (Azure OpenAI integration)
- MTOA.Interfaces (interface definitions)
- MTOA.Entities (domain models)
- MTOA.Shared (shared configurations)
- MTOA.GeneralServices (utility services)

### 2. WebImage (Dockerfile)
**Purpose**: Containerizes the MTOA.LinkGenerator web UI application

**What it does**:
- Provides the user-facing Razor Pages web interface
- Handles user authentication with cookie-based auth
- Manages links, groups, and categories
- Integrates with the LinkGenerator API for enhanced functionality

**Base Images**:
- Runtime: `mcr.microsoft.com/dotnet/aspnet:10.0`
- Build: `mcr.microsoft.com/dotnet/sdk:10.0`

**Exposed Ports**:
- 8080 (HTTP)
- 8081 (HTTPS)

**Entry Point**: `dotnet MTOA.LinkGenerator.dll`

**Project Dependencies**:
- MTOA.LinkGenerator (main Razor Pages application)
- MTOA.ServiceDefaults (service configuration)
- MTOA.Data.SQL (SQL Server data access)
- MTOA.Interfaces (interface definitions)
- MTOA.Entities (domain models)
- MTOA.Shared (shared configurations)
- MTOA.GeneralServices (utility services)

## Building Container Images

### Using Azure Container Registry (Recommended)
```powershell
# From repository root
.\infra\dev\Compile-Containers.ps1 -ResourceGroupName "your-rg" -RegistryName "your-acr"
```

This PowerShell script:
- Iterates through Dockerfiles in the containers folder
- Uses Azure CLI to build images in Azure Container Registry
- Tags images appropriately for the registry
- Logs the build process

### Using Docker CLI
```bash
# Build API image
docker build -t mtoa-linkgenerator-api:latest -f containers/ApiImage src/MTOA

# Build Web UI image
docker build -t mtoa-linkgenerator-web:latest -f containers/WebImage src/MTOA
```

### Using .NET CLI with Container Support
```bash
# From src/MTOA directory
dotnet publish MTOA.LinkGenerator.Api/MTOA.LinkGenerator.Api.csproj -c Release
dotnet publish MTOA.LinkGenerator/MTOA.LinkGenerator.csproj -c Release
```

## Running Containers Locally

### API Container
```bash
docker run -d \
  -p 54433:8080 \
  -e Data__ConnectionString="Server=sqlserver;Database=MtoaDb;User Id=sa;Password=YourPassword;" \
  -e AIOptions__Endpoint="https://your-openai.openai.azure.com/" \
  -e AIOptions__ApiKey="your-api-key" \
  -e AIOptions__DeploymentName="gpt-4" \
  --name mtoa-api \
  mtoa-linkgenerator-api:latest
```

### Web UI Container
```bash
docker run -d \
  -p 7266:8080 \
  -e Data__ConnectionString="Server=sqlserver;Database=MtoaDb;User Id=sa;Password=YourPassword;" \
  --name mtoa-web \
  mtoa-linkgenerator-web:latest
```

### Docker Compose Example
```yaml
version: '3.8'
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Password
    ports:
      - "1433:1433"
    volumes:
      - sqldata:/var/opt/mssql

  mtoa-api:
    build:
      context: ../src/MTOA
      dockerfile: ../../containers/ApiImage
    ports:
      - "54433:8080"
    environment:
      - Data__ConnectionString=Server=sqlserver;Database=MtoaDb;User Id=sa;Password=YourStrong@Password;TrustServerCertificate=True
      - AIOptions__Endpoint=${OPENAI_ENDPOINT}
      - AIOptions__ApiKey=${OPENAI_KEY}
      - AIOptions__DeploymentName=${OPENAI_DEPLOYMENT}
    depends_on:
      - sqlserver

  mtoa-web:
    build:
      context: ../src/MTOA
      dockerfile: ../../containers/WebImage
    ports:
      - "7266:8080"
    environment:
      - Data__ConnectionString=Server=sqlserver;Database=MtoaDb;User Id=sa;Password=YourStrong@Password;TrustServerCertificate=True
    depends_on:
      - mtoa-api
      - sqlserver

volumes:
  sqldata:
```

## Environment Variables

### Required for API Container
- `Data__ConnectionString`: SQL Server connection string
- `AIOptions__Endpoint`: Azure OpenAI endpoint URL
- `AIOptions__ApiKey`: Azure OpenAI API key
- `AIOptions__DeploymentName`: Azure OpenAI deployment/model name

### Required for Web UI Container
- `Data__ConnectionString`: SQL Server connection string

### Optional for Both
- `ASPNETCORE_ENVIRONMENT`: Environment name (Development, Staging, Production)
- `ASPNETCORE_URLS`: Custom URL bindings
- `Logging__LogLevel__Default`: Logging level (Information, Warning, Error, Debug)

## Health Checks

Both containers expose health check endpoints:
- **Endpoint**: `/health`
- **Expected Response**: HTTP 200 OK
- **Usage**: Configure in orchestrators (Kubernetes, Container Apps, Aspire)

```bash
# Check API health
curl http://localhost:54433/health

# Check Web UI health
curl http://localhost:7266/health
```

## Container Features

### Multi-Stage Builds
Both Dockerfiles use multi-stage builds:
1. **base**: Runtime environment (aspnet:10.0)
2. **build**: Build environment (sdk:10.0) with all dependencies
3. **publish**: Published output with optimizations
4. **final**: Minimal runtime image with published artifacts

Benefits:
- Smaller final image size
- Separation of build and runtime dependencies
- Improved security by excluding SDK tools
- Faster deployment and startup times

### Security Features
- Non-root user execution (`USER $APP_UID`)
- Server header disabled
- Exception handling to prevent information disclosure
- Support for secrets via environment variables or Azure Key Vault

## Deployment Targets

### Azure Container Apps
Recommended for production:
```bash
az containerapp create \
  --name mtoa-api \
  --resource-group your-rg \
  --image your-acr.azurecr.io/mtoa/api:latest \
  --target-port 8080 \
  --ingress external \
  --env-vars \
    Data__ConnectionString=secretref:db-connection \
    AIOptions__Endpoint=secretref:openai-endpoint
```

### Azure Kubernetes Service (AKS)
Create Kubernetes manifests for:
- Deployments (both API and Web UI)
- Services (ClusterIP for API, LoadBalancer for Web)
- ConfigMaps (non-sensitive configuration)
- Secrets (connection strings, API keys)
- Ingress (external access with TLS)

### Local Development with .NET Aspire
The preferred way to run during development:
```bash
cd src/MTOA
dotnet run --project MTOA.AppHost
```

Aspire automatically:
- Manages container lifecycle
- Configures service discovery
- Sets up health monitoring
- Provides dashboard at https://localhost:17XXX
- Handles connection string management

## Integration with .NET Aspire

These containers are designed to work seamlessly with .NET Aspire orchestration (MTOA.AppHost):
- Service discovery automatically configured
- Health checks monitored by orchestrator
- Connection strings managed centrally via appsettings.json
- OpenTelemetry traces and metrics collected
- Dashboard provides unified view of all services

## Troubleshooting

### Common Build Issues
1. **Context Path**: Ensure build context is `src/MTOA` when building
2. **Project References**: All referenced projects must exist in the context
3. **Restore Failures**: Check network connectivity for NuGet package restore

### Common Runtime Issues
1. **Connection Refused**: Verify SQL Server is accessible from container network
2. **AI Service Errors**: Check Azure OpenAI endpoint and credentials
3. **Port Conflicts**: Ensure host ports are not already in use
4. **Permission Errors**: Container runs as non-root; check file permissions

### Viewing Logs
```bash
# View API logs
docker logs mtoa-api

# Follow Web UI logs
docker logs -f mtoa-web

# View last 100 lines
docker logs --tail 100 mtoa-api
```

### Interactive Debugging
```bash
# Access container shell
docker exec -it mtoa-api /bin/bash

# Check running processes
docker exec mtoa-api ps aux

# View environment variables
docker exec mtoa-api printenv
```

## Performance Optimization

- **Build Cache**: Docker layer caching speeds up repeated builds
- **Multi-stage**: Only runtime dependencies in final image
- **Release Configuration**: Optimized compiled code
- **Connection Pooling**: Efficient database connection management
- **Response Caching**: Reduced API latency where applicable

## Related Documentation
- [API Documentation](../docs/api-documentation.md)
- [Web Documentation](../docs/web-documentation.md)
- [Infrastructure README](../infra/README.md)
- [Source Code README](../src/README.md)
- [Compile Containers Script](../infra/dev/Compile-Containers.ps1)
