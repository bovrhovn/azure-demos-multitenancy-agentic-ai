# MTOA.LinkGenerator.Api

REST API service for the Multi-Tenancy Orchestration Application providing AI-powered link recommendations and backend functionality.

## Overview

MTOA.LinkGenerator.Api is an ASP.NET Core minimal API service that provides RESTful endpoints for managing links, groups, and AI-powered recommendations. It integrates with Azure OpenAI for intelligent suggestions and uses SQL Server for data persistence.

## Purpose

This API service provides:
- AI-powered link and data recommendations
- Link generation services
- Group management endpoints
- Search functionality
- General utility APIs
- Background job processing with Hangfire

## Key Components

### Program.cs
Main application configuration including:
- Service defaults (health checks, telemetry, service discovery)
- CORS configuration for frontend access
- Azure OpenAI integration
- Hangfire for background jobs
- Exception handling middleware
- API endpoint mappings

### Endpoint Groups

#### 1. AI Recommendations (`/api/ai/*`)
**Purpose**: Provides AI-powered data recommendations
- Uses Azure OpenAI GPT models
- Generates intelligent suggestions based on user data
- Implements `DataRecommendationService`

#### 2. Link Generation (`/api/generation/*`)
**Purpose**: Link creation and management
- Create and manage link items
- Generate links using AI
- Batch operations support

#### 3. General APIs (`/api/general/*`)
**Purpose**: Utility and general-purpose endpoints
- Health checks
- Application settings
- Common operations

#### 4. Group Management (`/api/groups/*`)
**Purpose**: Link group organization
- Create, read, update, delete groups
- Group membership management
- Category associations

#### 5. Search (`/api/search/*`)
**Purpose**: Search functionality
- Search across links and groups
- Filter and sort capabilities
- Full-text search support

## Project Structure

```
MTOA.LinkGenerator.Api/
├── Program.cs                      # Application entry point and configuration
├── MTOA.LinkGenerator.Api.csproj   # Project file
├── appsettings.json                # Configuration settings
├── appsettings.Development.json    # Development overrides
├── Apis/                           # Endpoint implementations
│   ├── General/                    # General utility APIs
│   ├── Generation/                 # Link generation endpoints
│   ├── Groups/                     # Group management endpoints
│   ├── Recommendations/            # AI recommendation endpoints
│   └── Search/                     # Search endpoints
├── ApiAuth/                        # Authentication filters
│   └── ApiKeyEndpointFilter.cs     # API key authentication
└── HttpTests/                      # HTTP test files for development
```

## Dependencies

### Internal Projects
- **MTOA.ServiceDefaults**: Service configuration and extensions
- **MTOA.Data.SQL**: SQL Server data access layer
- **MTOA.Data.AI**: Azure OpenAI integration
- **MTOA.Interfaces**: Repository and service interfaces
- **MTOA.Entities**: Domain models
- **MTOA.Shared**: Shared options and configurations
- **MTOA.GeneralServices**: Utility services

### Key NuGet Packages
- Microsoft.AspNetCore.OpenApi
- Hangfire (background jobs)
- Azure SDK packages (for OpenAI)
- Dapper (via MTOA.Data.SQL)

## Configuration

### appsettings.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "AllowedHosts": "*",
  "Data": {
    "ConnectionString": "Server=localhost;Database=MtoaDb;..."
  },
  "AIOptions": {
    "Endpoint": "https://your-openai.openai.azure.com/",
    "ApiKey": "your-api-key",
    "DeploymentName": "gpt-4"
  }
}
```

### Environment Variables
- `Data__ConnectionString`: SQL Server connection string
- `AIOptions__Endpoint`: Azure OpenAI endpoint URL
- `AIOptions__ApiKey`: Azure OpenAI API key
- `AIOptions__DeploymentName`: Model deployment name
- `ASPNETCORE_ENVIRONMENT`: Environment (Development/Staging/Production)

### Using User Secrets (Development)
```bash
cd MTOA.LinkGenerator.Api
dotnet user-secrets set "AIOptions:ApiKey" "your-key"
dotnet user-secrets set "Data:ConnectionString" "your-connection"
```

## Running the API

### Standalone
```bash
cd src/MTOA/MTOA.LinkGenerator.Api
dotnet run
```

### Via Aspire (Recommended)
```bash
cd src/MTOA
dotnet run --project MTOA.AppHost
```

### Endpoints
- **HTTPS**: https://localhost:54433
- **HTTP**: http://localhost:54432
- **Health Check**: https://localhost:54433/health
- **OpenAPI/Swagger**: Available in Development mode

## API Endpoints

### AI Recommendations
```
GET  /api/ai/recommendations
POST /api/ai/recommendations
```

### Link Generation
```
GET    /api/generation/links
POST   /api/generation/links
PUT    /api/generation/links/{id}
DELETE /api/generation/links/{id}
```

### Groups
```
GET    /api/groups
GET    /api/groups/{id}
POST   /api/groups
PUT    /api/groups/{id}
DELETE /api/groups/{id}
```

### Search
```
GET /api/search?q={query}
GET /api/search/links?q={query}
GET /api/search/groups?q={query}
```

### General
```
GET /api/general/health
GET /api/general/settings
```

## Features

### AI Integration
- **Azure OpenAI Service**: GPT-4 or GPT-3.5 models
- **Recommendations**: Context-aware suggestions
- **Link Generation**: AI-powered link creation
- **Natural Language**: Process user queries

### Background Jobs
- **Hangfire**: In-memory storage for development
- **Scheduled Tasks**: Periodic maintenance operations
- **Async Processing**: Long-running operations
- **Job Dashboard**: Available at `/hangfire` (in development)

### CORS Configuration
- Configured for frontend application access
- Policy name: `CorsPolicyFrontEnd`
- Allows specific origins defined in configuration

### Exception Handling
- Global exception handler
- Returns structured error responses
- Prevents sensitive information disclosure
- HTTP 400 for validation errors

### Authentication
- API key authentication filter available
- Can be enabled per endpoint or group
- Configured via `ApiKeyEndpointFilter`

## Development

### HTTP Test Files
The `HttpTests/` folder contains `.http` files for testing endpoints:
- Use with REST Client extension in VS Code
- Or JetBrains HTTP Client in Rider
- Quick way to test API during development

### Hot Reload
Supports hot reload during development:
```bash
dotnet watch --project MTOA.LinkGenerator.Api
```

### Logging
- Console logging enabled
- Debug output in development
- Structured logging with categories
- OpenTelemetry traces for distributed tracing

## Testing

### Manual Testing
1. Start the API (via AppHost or standalone)
2. Use HTTP test files in `HttpTests/` folder
3. Or use tools like Postman, curl, or browsers

### Example Requests

#### Get Recommendations
```bash
curl -X GET https://localhost:54433/api/ai/recommendations \
  -H "Content-Type: application/json"
```

#### Create Group
```bash
curl -X POST https://localhost:54433/api/groups \
  -H "Content-Type: application/json" \
  -d '{"name": "My Group", "description": "Test group"}'
```

#### Search Links
```bash
curl https://localhost:54433/api/search/links?q=documentation
```

## Security

### Best Practices
- Server header disabled (`settings.AddServerHeader = false`)
- HTTPS enforced in production
- Input validation on all endpoints
- SQL injection prevention (parameterized queries via Dapper)
- Exception details hidden in production

### API Key Authentication
Implement for sensitive endpoints:
```csharp
app.MapGroup("/api/sensitive")
   .MapMyApis()
   .AddEndpointFilter<ApiKeyEndpointFilter>();
```

## Performance

### Optimizations
- Async/await for I/O operations
- Connection pooling for database
- Minimal API for reduced overhead
- Efficient JSON serialization

### Monitoring
- OpenTelemetry integration via ServiceDefaults
- Health checks for dependencies
- Metrics collection
- Distributed tracing

## Deployment

### Container
Build and run as Docker container:
```bash
docker build -t mtoa-api -f containers/ApiImage src/MTOA
docker run -p 8080:8080 -e Data__ConnectionString="..." mtoa-api
```

### Azure Container Apps
```bash
az containerapp create \
  --name mtoa-api \
  --resource-group your-rg \
  --image your-acr.azurecr.io/mtoa/api:latest \
  --target-port 8080 \
  --ingress external
```

### Azure App Service
Deploy directly from Visual Studio or using CLI:
```bash
az webapp up --name mtoa-api --resource-group your-rg
```

## Troubleshooting

### Common Issues

**AI Service Errors**
- Verify Azure OpenAI endpoint and credentials
- Check deployment name matches your Azure resource
- Ensure quota and rate limits not exceeded

**Database Connection Failures**
- Verify SQL Server is running and accessible
- Check connection string format
- Ensure database exists (run init scripts)

**CORS Errors**
- Check CORS policy configuration
- Verify frontend origin is allowed
- Ensure policy is applied to routes

**Port Already in Use**
- Change port in Program.cs or launchSettings.json
- Or terminate process using the port

### Viewing Logs
```bash
# When running standalone
dotnet run --project MTOA.LinkGenerator.Api

# Logs appear in console
# For more detail, set environment variable:
# ASPNETCORE_ENVIRONMENT=Development
```

## Related Documentation
- [API Documentation](../../../docs/api-documentation.md)
- [Source Code README](../README.md)
- [Data.AI Project](../MTOA.Data.AI/README.md)
- [Data.SQL Project](../MTOA.Data.SQL/README.md)
