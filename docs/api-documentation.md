# API Documentation - MTOA.LinkGenerator.Api

## Overview

The **MTOA.LinkGenerator.Api** is a REST API service built with ASP.NET Core that provides AI-powered link recommendations and backend functionality for the Multi-Tenancy Orchestration Application. It integrates with Azure OpenAI to generate intelligent link suggestions and category recommendations.

## Technology Stack

- **Framework**: ASP.NET Core (.NET 10.0)
- **API Style**: Minimal APIs with endpoint routing
- **AI Integration**: Azure OpenAI (GPT models)
- **Data Access**: Dapper ORM with SQL Server
- **Observability**: OpenTelemetry with Azure Monitor
- **Architecture**: Microservices pattern with .NET Aspire orchestration

## Project Structure

```
MTOA.LinkGenerator.Api/
├── Apis/
│   ├── Generation/          # Link generation endpoints
│   └── Recommendations/     # Category recommendation endpoints
├── Program.cs               # Application entry point
└── appsettings.json        # Configuration
```

## Application Entry Point

**File**: [`src/MTOA/MTOA.LinkGenerator.Api/Program.cs`](../src/MTOA/MTOA.LinkGenerator.Api/Program.cs)

The API initializes with the following services:

### Service Configuration

```csharp
builder.AddServiceDefaults();              // OpenTelemetry, health checks, service discovery
builder.AddOptionsDefault();               // Configuration options validation
builder.AddDataServicesDefault();          // Database connections and repositories
builder.AddCorsDefault();                  // CORS policy for frontend access
```

### AI Services Configuration

The API integrates with Azure OpenAI for AI-powered features:

```csharp
builder.Services.AddScoped<IRecommendationService, DataRecommendationService>();
builder.Services.AddScoped<ILinkGenerationService, LinkGenerationService>();
```

**Configuration Options** (in `appsettings.json`):
```json
{
  "AI": {
    "Endpoint": "https://your-openai-endpoint.openai.azure.com/",
    "DeploymentName": "gpt-4",
    "ApiKey": "your-api-key-or-use-managed-identity"
  }
}
```

### Middleware Pipeline

1. **Default Endpoints**: Health check endpoints (`/health`, `/alive`)
2. **CORS**: Allows frontend access
3. **Authorization**: Authentication/authorization middleware
4. **Exception Handler**: Global error handling returning HTTP 400 with error messages

## REST API Endpoints

### 1. Recommendation Endpoints

**Base Route**: `/api/ai`

#### Get Category Recommendations

**Endpoint**: `GET /api/ai/recommendations`

**Description**: Generates AI-powered technical term recommendations for a given category using Azure OpenAI.

**Implementation**: [`src/MTOA/MTOA.LinkGenerator.Api/Apis/Recommendations/RecommendationApis.cs`](../src/MTOA/MTOA.LinkGenerator.Api/Apis/Recommendations/RecommendationApis.cs)

**Query Parameters**:
- `category` (string, required): The category for which to generate recommendations

**Response**: `200 OK`
```json
[
  "Azure Functions",
  "Azure App Service",
  "Azure Kubernetes Service",
  "Azure Container Apps",
  ...
]
```

**Example Request**:
```bash
curl -X GET "https://api.example.com/api/ai/recommendations?category=Cloud%20Services"
```

**How It Works**:
1. Receives category parameter
2. Constructs prompt: "Provide technical term recommendations for the category: {category}"
3. Sends request to Azure OpenAI with system message focused on Microsoft products
4. Parses semicolon-separated response
5. Returns array of recommendation strings

### 2. Link Generation Endpoints

**Base Route**: `/api/generation`

#### Generate Links with Model Context Protocol (MCP)

**Endpoint**: `POST /api/generation/links`

**Description**: Generates AI-powered link recommendations with titles, URLs, and descriptions based on category and topics using Azure OpenAI's Model Context Protocol.

**Implementation**: [`src/MTOA/MTOA.LinkGenerator.Api/Apis/Generation/GenerateLinksApis.cs`](../src/MTOA/MTOA.LinkGenerator.Api/Apis/Generation/GenerateLinksApis.cs)

**Request Body** ([`RequestLinkGeneration`](../src/MTOA/MTOA.LinkGenerator.Api/Apis/Generation/RequestLinkGeneration.cs)):
```json
{
  "category": "Cloud Computing",
  "topics": [
    "Azure Functions",
    "Serverless Architecture",
    "Event-Driven Systems"
  ]
}
```

**Response**: `200 OK` ([`ResponseLinkGeneration[]`](../src/MTOA/MTOA.LinkGenerator.Api/Apis/Generation/ResponseLinkGeneration.cs))
```json
[
  {
    "index": 0,
    "title": "Azure Functions Documentation",
    "linkUrl": "https://docs.microsoft.com/azure/azure-functions/",
    "description": "Comprehensive guide to Azure Functions serverless compute",
    "datePublished": "12/15/2024"
  },
  {
    "index": 1,
    "title": "Serverless Architecture Patterns",
    "linkUrl": "https://docs.microsoft.com/azure/architecture/serverless/",
    "description": "Best practices for serverless architecture design",
    "datePublished": "12/15/2024"
  }
]
```

**Example Request**:
```bash
curl -X POST "https://api.example.com/api/generation/links" \
  -H "Content-Type: application/json" \
  -d '{
    "category": "Cloud Computing",
    "topics": ["Azure Functions", "Serverless Architecture"]
  }'
```

## AI Integration Services

### DataRecommendationService

**File**: [`src/MTOA/MTOA.Data.AI/DataRecommendationService.cs`](../src/MTOA/MTOA.Data.AI/DataRecommendationService.cs)

**Purpose**: Provides AI-powered category recommendations using Azure OpenAI.

**Key Features**:
- Supports both API Key and Managed Identity authentication
- Configurable temperature, TopP, frequency and presence penalties
- Returns semicolon-separated results as string array
- System message focuses on Microsoft technical terms
- Configurable maximum results (default: 20)

**Interface**: [`IRecommendationService`](../src/MTOA/MTOA.Interfaces/Generation/IRecommendationService.cs)

**Method**:
```csharp
Task<IReadOnlyList<string>> GetRecommendationsAsync(string prompt, int maxResults = 20)
```

**Azure OpenAI Configuration**:
```csharp
Temperature = 1.0f
TopP = 1.0f
FrequencyPenalty = 0.0f
PresencePenalty = 0.0f
```

### LinkGenerationService

**File**: [`src/MTOA/MTOA.Data.AI/LinkGenerationService.cs`](../src/MTOA/MTOA.Data.AI/LinkGenerationService.cs)

**Purpose**: Generates structured link recommendations with titles, URLs, and descriptions.

**Key Features**:
- Uses Azure OpenAI with structured output via Model Context Protocol
- JSON schema-based response parsing
- Includes LastUpdated timestamp for each link
- Error handling with fallback to empty list

**Interface**: [`ILinkGenerationService`](../src/MTOA/MTOA.Interfaces/Generation/ILinkGenerationService.cs)

**Method**:
```csharp
Task<IReadOnlyList<LinkGenerationModel>> GetLinksAsync(string category, List<string> topics)
```

**Model**: [`LinkGenerationModel`](../src/MTOA/MTOA.Entities/LinkGenerationModel.cs)
```csharp
public class LinkGenerationModel
{
    public string Title { get; set; }
    public string Url { get; set; }
    public string Description { get; set; }
    public DateTime LastUpdated { get; set; }
}
```

## Data Access Layer

### Data Repository Pattern

**Base Repository**: [`src/MTOA/MTOA.Data.SQL/General/BaseRepository.cs`](../src/MTOA/MTOA.Data.SQL/General/BaseRepository.cs)

All repositories inherit from `BaseRepository<TEntity>` which provides:
- Generic CRUD operations
- Connection management via `IDbConnection`
- Async/await patterns
- Return types: `ReturnObject<T>`, `OperationStatus<T>`, `List<T>`

**Interface**: [`IDataRepository<TEntity>`](../src/MTOA/MTOA.Interfaces/General/IDataRepository.cs)

**Available Repositories**:

1. **SettingsService** ([`src/MTOA/MTOA.Data.SQL/General/SettingsService.cs`](../src/MTOA/MTOA.Data.SQL/General/SettingsService.cs))
   - Interface: [`ISettingsService`](../src/MTOA/MTOA.Interfaces/General/ISettingsService.cs)
   - Purpose: Manages application settings per user
   - Key Methods: `GetSettingsAsync(userId)`, `AddAsync(settings)`, `UpdateAsync(settings)`

2. **PhraseUserService** ([`src/MTOA/MTOA.Data.SQL/General/PhraseUserService.cs`](../src/MTOA/MTOA.Data.SQL/General/PhraseUserService.cs))
   - Interface: [`IUserService`](../src/MTOA/MTOA.Interfaces/General/IUserService.cs)
   - Purpose: User authentication and management
   - Key Methods: `GetByPhraseAsync(phrase)`, `AddAsync(user)`, `ExistsAsync(email)`

3. **GroupRepository** ([`src/MTOA/MTOA.Data.SQL/General/GroupRepository.cs`](../src/MTOA/MTOA.Data.SQL/General/GroupRepository.cs))
   - Interface: [`IGroupRepository`](../src/MTOA/MTOA.Interfaces/General/IGroupRepository.cs)
   - Purpose: Manages link groups
   - Key Methods: `GetAsync(userId)`, `AddAsync(group)`, `UpdateAsync(group)`, `DeleteAsync(id)`

4. **CategoryReadRepository** ([`src/MTOA/MTOA.Data.SQL/Read/CategoryReadRepository.cs`](../src/MTOA/MTOA.Data.SQL/Read/CategoryReadRepository.cs))
   - Interface: [`ICategoryReadRepository`](../src/MTOA/MTOA.Interfaces/Read/ICategoryReadRepository.cs)
   - Purpose: Read-only category data access
   - Key Methods: `GetAsync()`, `SearchAsync(searchTerm)`

### Database Connection

**Connection Setup**: [`src/MTOA/MTOA.ServiceDefaults/ServiceDefaultsExtensions.cs`](../src/MTOA/MTOA.ServiceDefaults/ServiceDefaultsExtensions.cs)

```csharp
builder.Services.AddSingleton<IDbConnection>(sp =>
{
    var opts = sp.GetRequiredService<IOptions<DataOptions>>().Value;
    return new SqlConnection(opts.ConnectionString);
});
```

**Configuration** ([`DataOptions`](../src/MTOA/MTOA.Shared/DataOptions.cs)):
```json
{
  "Data": {
    "ConnectionString": "Server=localhost;Database=MTOADb;Integrated Security=true;",
    "DataSource": "sql-local"
  }
}
```

**Supported Data Sources**:
- `sql-local`: Local SQL Server
- `sql-azure`: Azure SQL Database
- `cosmosdb`: Azure Cosmos DB (not yet implemented)

### Dapper Extensions

**File**: [`src/MTOA/MTOA.Data.SQL/General/DapperExtensions.cs`](../src/MTOA/MTOA.Data.SQL/General/DapperExtensions.cs)

Custom extension methods for Dapper operations, providing reusable query patterns and simplified data access.

## Shared Configuration and Options

### AIOptions

**File**: [`src/MTOA/MTOA.Shared/AIOptions.cs`](../src/MTOA/MTOA.Shared/AIOptions.cs)

Configuration for Azure OpenAI service:
```csharp
public class AIOptions
{
    public const string SectionName = "AI";
    
    [Required] public string Endpoint { get; set; }
    [Required] public string DeploymentName { get; set; }
    public string ApiKey { get; set; }  // Optional if using Managed Identity
}
```

### DataOptions

**File**: [`src/MTOA/MTOA.Shared/DataOptions.cs`](../src/MTOA/MTOA.Shared/DataOptions.cs)

Database connection configuration:
```csharp
public class DataOptions
{
    public const string SectionName = "Data";
    
    [Required] public string ConnectionString { get; set; }
    public string DataSource { get; set; } = "sql-local";
}
```

### CorsOptions

**File**: [`src/MTOA/MTOA.Shared/CorsOptions.cs`](../src/MTOA/MTOA.Shared/CorsOptions.cs)

CORS policy configuration:
```csharp
public class CorsOptions
{
    public const string SectionName = "Cors";
    public string[] AllowedOrigins { get; set; }
}
```

### API Route Names

**File**: [`src/MTOA/MTOA.Shared/ApiRouteNames.cs`](../src/MTOA/MTOA.Shared/ApiRouteNames.cs)

Centralized API route definitions:
```csharp
public static class ApiRouteNames
{
    public const string AIBaseRoute = "/api/ai";
    public const string GenerationBaseRoute = "/api/generation";
}
```

## Service Defaults

**File**: [`src/MTOA/MTOA.ServiceDefaults/ServiceDefaultsExtensions.cs`](../src/MTOA/MTOA.ServiceDefaults/ServiceDefaultsExtensions.cs)

The **MTOA.ServiceDefaults** project provides shared configuration for both API and Web applications:

### Key Features

1. **OpenTelemetry Integration**
   - Metrics: ASP.NET Core, HTTP Client, Runtime instrumentation
   - Tracing: Request tracing with automatic HTTP client instrumentation
   - Logging: Structured logging with scopes and formatted messages
   - Exporters: OTLP and Azure Monitor

2. **Health Checks**
   - `/health`: Full health check endpoint
   - `/alive`: Liveness probe (tagged with "live")

3. **Service Discovery**
   - Automatic service discovery using .NET Aspire
   - HTTPS-only scheme enforcement
   - Standard resilience patterns for HTTP clients

4. **Response Compression**
   - GZIP compression with optimal level
   - Reduces response payload size

5. **CORS Configuration**
   - Configurable allowed origins
   - Support for any header and method
   - Optional credential support

6. **Dependency Injection Extensions**
   - `AddServiceDefaults()`: Core services (telemetry, health, discovery)
   - `AddOptionsDefault()`: Configuration validation
   - `AddDataServicesDefault()`: Database and repositories
   - `AddCorsDefault()`: CORS policies

## Error Handling

The API uses a global exception handler:

```csharp
app.UseExceptionHandler(options =>
{
    options.Run(async context =>
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "application/json";
        var exception = context.Features.Get<IExceptionHandlerFeature>();
        if (exception != null)
        {
            var message = $"{exception.Error.Message}";
            await context.Response.WriteAsync(message).ConfigureAwait(false);
        }
    });
});
```

**Error Response**:
- Status Code: `400 Bad Request`
- Content-Type: `application/json`
- Body: Error message string

## Security Considerations

1. **Server Header Removal**: `AddServerHeader = false` to hide server information
2. **HTTPS**: HTTPS redirection enabled
3. **CORS**: Explicit origin whitelisting
4. **Authentication**: Uses Managed Identity or API keys for Azure OpenAI
5. **Authorization**: Authorization middleware enabled (implementation in frontend)

## Observability and Monitoring

### Logging

Uses `ILogger` with structured logging:
```csharp
logger.LogInformation("Loading recommendations for category: {Category}", category);
logger.LogError(e, "Error getting category recommendations.");
```

### Telemetry

- **Metrics**: Request counts, durations, error rates
- **Traces**: Distributed tracing across services
- **Logs**: Centralized logging with OpenTelemetry

### Health Endpoints

- **`/health`**: Complete health check including dependencies
- **`/alive`**: Simple liveness check for orchestrators

## Development and Testing

### Running the API

1. Configure `appsettings.json` with connection strings and AI credentials
2. Run via .NET Aspire AppHost: `dotnet run --project MTOA.AppHost`
3. Or run directly: `dotnet run --project MTOA.LinkGenerator.Api`

### Testing Endpoints

Use the provided HTTP test files in [`src/MTOA/MTOA.LinkGenerator.Api/HttpTests/`](../src/MTOA/MTOA.LinkGenerator.Api/HttpTests/)

### Configuration

Development settings in `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "Data": {
    "ConnectionString": "Server=localhost;Database=MTOADb;Integrated Security=true;TrustServerCertificate=true;",
    "DataSource": "sql-local"
  },
  "AI": {
    "Endpoint": "https://your-dev-openai.openai.azure.com/",
    "DeploymentName": "gpt-4",
    "ApiKey": "dev-api-key"
  },
  "Cors": {
    "AllowedOrigins": ["https://localhost:7001", "http://localhost:5001"]
  }
}
```

## Additional Resources

- [Entity Models Documentation](./database-documentation.md#entity-models)
- [Database Schema](./database-documentation.md)
- [Web Application Documentation](./web-documentation.md)
- [Azure OpenAI Documentation](https://learn.microsoft.com/azure/ai-services/openai/)
- [.NET Aspire Documentation](https://learn.microsoft.com/dotnet/aspire/)
- [Dapper Documentation](https://github.com/DapperLib/Dapper)

## API Endpoint Summary

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/ai/recommendations?category={category}` | Get AI-powered category recommendations |
| POST | `/api/generation/links` | Generate AI-powered link recommendations |
| GET | `/health` | Health check endpoint |
| GET | `/alive` | Liveness check endpoint |
