# MTOA.ServiceDefaults

Shared service configuration and extensions for .NET Aspire applications in the Multi-Tenancy Orchestration Application.

## Overview

MTOA.ServiceDefaults provides common service configurations, telemetry setup, health checks, and dependency injection extensions used across all MTOA services. It standardizes application setup following .NET Aspire patterns.

## Purpose

This project provides:
- OpenTelemetry configuration for observability
- Health check setup
- Service discovery integration
- HTTP client defaults with resilience
- Data service registration
- CORS configuration
- Response compression
- Common middleware extensions

## Key File

### ServiceDefaultsExtensions.cs
Main extension methods for service configuration.

## Core Extensions

### Service Configuration Architecture

```mermaid
graph TB
    subgraph "Application Builder"
        WebApp[Web Application<br/>Builder]
        WebApp --> ServiceDefaults[AddServiceDefaults]
    end
    
    subgraph "ServiceDefaults Configuration"
        ServiceDefaults --> OpenTel[ConfigureOpenTelemetry]
        ServiceDefaults --> Health[AddDefaultHealthChecks]
        ServiceDefaults --> HttpContext[HttpContextAccessor]
        ServiceDefaults --> Compression[Response Compression]
        ServiceDefaults --> Discovery[Service Discovery]
        ServiceDefaults --> Cache[Memory Cache]
        ServiceDefaults --> HttpClients[HTTP Client Defaults]
    end
    
    subgraph "OpenTelemetry Setup"
        OpenTel --> Tracing[Distributed Tracing]
        OpenTel --> Metrics[Metrics Collection]
        OpenTel --> Logging[Logging Integration]
        
        Tracing --> ASPNet[ASP.NET Core Traces]
        Tracing --> HttpClient[HTTP Client Traces]
        Tracing --> SQLClient[SQL Client Traces]
        
        Metrics --> Runtime[Runtime Metrics]
        Metrics --> AspNetMetrics[ASP.NET Metrics]
        Metrics --> HttpMetrics[HTTP Metrics]
        
        Logging --> Console[Console Logger]
        Logging --> AzMonitor[Azure Monitor]
    end
    
    subgraph "Health Checks"
        Health --> LiveCheck[Liveness Check<br/>/alive]
        Health --> HealthCheck[Health Check<br/>/health]
    end
    
    subgraph "HTTP Resilience"
        HttpClients --> Retry[Retry Policy]
        HttpClients --> Timeout[Timeout Policy]
        HttpClients --> CircuitBreaker[Circuit Breaker]
        HttpClients --> ServiceDiscovery[Service Discovery]
    end
    
    style ServiceDefaults fill:#e1f5ff
    style OpenTel fill:#f5e1ff
    style Health fill:#e1ffe1
    style HttpClients fill:#ffe1e1
```

## Extension Methods Overview

```mermaid
graph LR
    subgraph "ServiceDefaults Extensions"
        AddSvcDefaults[AddServiceDefaults]
        AddOptionsDefault[AddOptionsDefault]
        AddDataSvcDefault[AddDataServicesDefault]
        AddDataSvcFE[AddDataServicesForFrontend]
        AddCorsDefault[AddCorsDefault]
    end
    
    subgraph "Configured Services"
        AddSvcDefaults --> OT[OpenTelemetry]
        AddSvcDefaults --> HC[Health Checks]
        AddSvcDefaults --> SD[Service Discovery]
        
        AddOptionsDefault --> AIO[AIOptions]
        AddOptionsDefault --> DO[DataOptions]
        AddOptionsDefault --> EO[EmailOptions]
        
        AddDataSvcDefault --> Repos[Repositories]
        AddDataSvcDefault --> AISvc[AI Services]
        
        AddDataSvcFE --> FERepos[Frontend Repos]
        AddDataSvcFE --> GenSvc[General Services]
        
        AddCorsDefault --> CORS[CORS Policy]
    end
    
    style AddSvcDefaults fill:#e1f5ff
    style AddOptionsDefault fill:#ffe1ff
    style AddDataSvcDefault fill:#f5e1ff
```

### AddServiceDefaults()
Configures standard services for all applications.

**What it configures**:
- OpenTelemetry (traces, metrics, logs)
- Health checks
- HTTP context accessor
- Response compression (Gzip)
- Service discovery
- Memory cache
- HTTP client defaults with resilience

**Usage**:
```csharp
var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();  // Add all standard configurations
```

**Implementation**:
```csharp
public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder) 
    where TBuilder : IHostApplicationBuilder
{
    builder.ConfigureOpenTelemetry();
    builder.AddDefaultHealthChecks();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddResponseCompression(options => 
        options.Providers.Add<GzipCompressionProvider>());
    builder.Services.AddServiceDiscovery();
    builder.Services.AddMemoryCache();
    builder.Services.ConfigureHttpClientDefaults(http =>
    {
        http.AddStandardResilienceHandler();
        http.AddServiceDiscovery();
    });
    return builder;
}
```

## Telemetry Configuration

### ConfigureOpenTelemetry()
Sets up comprehensive observability.

**Features**:
- Distributed tracing
- Metrics collection
- Logging integration
- Azure Monitor export (optional)

**Implementation**:
```csharp
public static TBuilder ConfigureOpenTelemetry<TBuilder>(this TBuilder builder) 
    where TBuilder : IHostApplicationBuilder
{
    builder.Services.AddOpenTelemetry()
        .WithTracing(tracing =>
        {
            tracing.AddAspNetCoreInstrumentation()
                   .AddHttpClientInstrumentation()
                   .AddSqlClientInstrumentation();
        })
        .WithMetrics(metrics =>
        {
            metrics.AddAspNetCoreInstrumentation()
                   .AddHttpClientInstrumentation()
                   .AddRuntimeInstrumentation();
        });
    
    if (builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"] != null)
    {
        builder.Services.AddOpenTelemetry()
            .UseAzureMonitor();
    }
    
    return builder;
}
```

**Instrumentation Sources**:
- ASP.NET Core (HTTP requests, routing)
- HTTP Client (outbound requests)
- SQL Client (database queries)
- Runtime (GC, thread pool, exceptions)

## Health Checks

### AddDefaultHealthChecks()
Configures standard health endpoints.

**Endpoints**:
- `/health`: Overall health status
- `/health/live`: Liveness probe (is app running?)
- `/health/ready`: Readiness probe (is app ready for traffic?)

**Usage**:
```csharp
builder.AddDefaultHealthChecks();

var app = builder.Build();
app.MapDefaultEndpoints();  // Maps health check endpoints
```

**Implementation**:
```csharp
public static TBuilder AddDefaultHealthChecks<TBuilder>(this TBuilder builder) 
    where TBuilder : IHostApplicationBuilder
{
    builder.Services.AddHealthChecks()
        .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live" });
    
    return builder;
}
```

### MapDefaultEndpoints()
Maps health check endpoints in the application.

```csharp
public static WebApplication MapDefaultEndpoints(this WebApplication app)
{
    app.MapHealthChecks("/health");
    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("live")
    });
    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready")
    });
    
    return app;
}
```

## Data Service Extensions

### AddOptionsDefault()
Registers standard configuration options.

**What it registers**:
```csharp
public static IHostApplicationBuilder AddOptionsDefault(this IHostApplicationBuilder builder)
{
    builder.Services.AddOptions<DataOptions>()
        .Bind(builder.Configuration.GetSection(DataOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();
    
    builder.Services.AddOptions<EmailOptions>()
        .Bind(builder.Configuration.GetSection(EmailOptions.SectionName));
    
    return builder;
}
```

### AddDataServicesDefault()
Registers common data repositories and services.

**Registered Services**:
```csharp
public static IHostApplicationBuilder AddDataServicesDefault(this IHostApplicationBuilder builder)
{
    // Read repositories
    builder.Services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
    builder.Services.AddScoped<IGroupReadRepository, GroupReadRepository>();
    
    // General repositories
    builder.Services.AddScoped<IGroupRepository, GroupRepository>();
    builder.Services.AddScoped<ISettingsService, SettingsService>();
    
    // Utilities
    builder.Services.AddScoped<IEmailService, AcsEmailService>();
    
    return builder;
}
```

### AddDataServicesForFrontend()
Registers frontend-specific data services.

```csharp
public static IHostApplicationBuilder AddDataServicesForFrontend(this IHostApplicationBuilder builder)
{
    // Additional services specific to web UI
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IPhraseUserService, PhraseUserService>();
    
    return builder;
}
```

## CORS Configuration

### AddCorsDefault()
Configures CORS policies for API access.

**Implementation**:
```csharp
public static IHostApplicationBuilder AddCorsDefault(this IHostApplicationBuilder builder)
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(GeneralStrings.CorsPolicyFrontEnd, policy =>
        {
            policy.WithOrigins(builder.Configuration["Cors:AllowedOrigins"]?.Split(',') ?? Array.Empty<string>())
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
    });
    
    return builder;
}
```

**Usage**:
```csharp
builder.AddCorsDefault();

var app = builder.Build();
app.UseCors(GeneralStrings.CorsPolicyFrontEnd);
```

## HTTP Client Configuration

### Standard Resilience
Automatically configured for all HTTP clients:

**Features**:
- Retry policy (exponential backoff)
- Circuit breaker
- Timeout policy
- Request hedging

**Configuration**:
```csharp
builder.Services.ConfigureHttpClientDefaults(http =>
{
    http.AddStandardResilienceHandler();
    http.AddServiceDiscovery();
});
```

**Creating a Client**:
```csharp
// In services
builder.Services.AddHttpClient("LinkGeneratorApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:54433");
});

// Usage
public class MyService
{
    private readonly HttpClient _httpClient;
    
    public MyService(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient("LinkGeneratorApi");
    }
}
```

## Service Discovery

Enables automatic service location in .NET Aspire:

**Configuration**:
```csharp
builder.Services.AddServiceDiscovery();
```

**Usage**:
```csharp
// Automatically resolves service by name
var client = httpClientFactory.CreateClient();
var response = await client.GetAsync("https://linkgenerator-api/health");
```

## Response Compression

Gzip compression for HTTP responses:

**Configuration**:
```csharp
builder.Services.AddResponseCompression(options => 
    options.Providers.Add<GzipCompressionProvider>());

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
    options.Level = CompressionLevel.Optimal);
```

**Usage in Application**:
```csharp
var app = builder.Build();
app.UseResponseCompression();
```

**Benefits**:
- Reduced bandwidth
- Faster response times
- Better performance on slow connections

## Project Structure

```
MTOA.ServiceDefaults/
├── MTOA.ServiceDefaults.csproj
└── ServiceDefaultsExtensions.cs    # All extension methods
```

## Dependencies

### NuGet Packages
- **Aspire.Hosting.AppHost**: Aspire hosting support
- **Azure.Monitor.OpenTelemetry.AspNetCore**: Azure Monitor integration
- **Microsoft.Extensions.ServiceDiscovery**: Service discovery
- **OpenTelemetry**: Telemetry SDK
- **OpenTelemetry.Instrumentation.AspNetCore**: ASP.NET instrumentation
- **OpenTelemetry.Instrumentation.Http**: HTTP instrumentation
- **OpenTelemetry.Instrumentation.SqlClient**: SQL instrumentation

### Internal Dependencies
- **MTOA.Data.SQL**: Data access implementations
- **MTOA.Interfaces**: Service interfaces
- **MTOA.Shared**: Configuration options
- **MTOA.GeneralServices**: Utility services

## Usage Example

### Complete Application Setup
```csharp
var builder = WebApplication.CreateBuilder(args);

// Add service defaults (includes telemetry, health checks, etc.)
builder.AddServiceDefaults();

// Add configuration options
builder.AddOptionsDefault();

// Add data services
builder.AddDataServicesDefault();

// Add CORS for API
builder.AddCorsDefault();

// Add application-specific services
builder.Services.AddRazorPages();

var app = builder.Build();

// Map health check endpoints
app.MapDefaultEndpoints();

// Use standard middleware
app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseRouting();
app.UseCors(GeneralStrings.CorsPolicyFrontEnd);
app.UseAuthorization();

// Map application endpoints
app.MapRazorPages();

app.Run();
```

## Observability

### Viewing Telemetry

**Aspire Dashboard**:
- Traces: See distributed traces across services
- Metrics: View performance metrics
- Logs: Structured logging output

**Azure Monitor**:
```json
{
  "APPLICATIONINSIGHTS_CONNECTION_STRING": "InstrumentationKey=...;IngestionEndpoint=..."
}
```

### Custom Traces
```csharp
using var activity = ActivitySource.StartActivity("CustomOperation");
activity?.SetTag("userId", userId);
activity?.SetTag("operation", "CreateGroup");

// Do work
await _repository.CreateGroupAsync(group);
```

### Custom Metrics
```csharp
var meter = new Meter("MTOA.LinkGenerator");
var counter = meter.CreateCounter<int>("groups_created");

counter.Add(1);
```

## Benefits

### Consistency
- All services use the same configuration
- Standardized telemetry and monitoring
- Uniform error handling

### Maintainability
- Single place to update service configuration
- Easier to add new services
- Consistent patterns across projects

### Observability
- Comprehensive tracing
- Metrics collection
- Centralized logging
- Azure Monitor integration

### Resilience
- Automatic retries
- Circuit breaker pattern
- Timeout handling
- Service discovery

## Testing

### Unit Testing
Mock the builder:
```csharp
var builder = Host.CreateApplicationBuilder();
builder.AddServiceDefaults();

var host = builder.Build();
var healthChecks = host.Services.GetService<HealthCheckService>();
Assert.NotNull(healthChecks);
```

### Integration Testing
Use test configuration:
```csharp
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    EnvironmentName = "Testing"
});
builder.AddServiceDefaults();
```

## Related Documentation
- [.NET Aspire Documentation](https://learn.microsoft.com/dotnet/aspire/)
- [OpenTelemetry .NET](https://opentelemetry.io/docs/languages/net/)
- [AppHost Project](../MTOA.AppHost/README.md)
- [Shared Project](../MTOA.Shared/README.md)

## Microsoft Documentation Resources

### .NET Aspire
- [.NET Aspire overview](https://learn.microsoft.com/dotnet/aspire/get-started/aspire-overview)
- [.NET Aspire service defaults](https://learn.microsoft.com/dotnet/aspire/fundamentals/service-defaults)
- [Service discovery in .NET Aspire](https://learn.microsoft.com/dotnet/aspire/service-discovery/overview)

### OpenTelemetry
- [Observability with OpenTelemetry](https://learn.microsoft.com/dotnet/core/diagnostics/observability-with-otel)
- [.NET observability with OpenTelemetry](https://learn.microsoft.com/dotnet/core/diagnostics/observability-with-otel)
- [OpenTelemetry .NET documentation](https://opentelemetry.io/docs/languages/net/)
- [Collect telemetry with OpenTelemetry](https://learn.microsoft.com/dotnet/core/diagnostics/observability-otlp-example)

### Health Checks
- [Health checks in ASP.NET Core](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks)
- [Health monitoring](https://learn.microsoft.com/dotnet/architecture/microservices/implement-resilient-applications/monitor-app-health)

### Resilience and HTTP Clients
- [Make HTTP requests with IHttpClientFactory](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests)
- [IHttpClientFactory for resilient HTTP requests](https://learn.microsoft.com/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests)
- [Implement resilient applications](https://learn.microsoft.com/dotnet/architecture/microservices/implement-resilient-applications/)

### Configuration
- [Configuration in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/)
- [Options pattern in .NET](https://learn.microsoft.com/dotnet/core/extensions/options)

### Logging
- [Logging in .NET](https://learn.microsoft.com/dotnet/core/extensions/logging)
- [Logging in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/logging/)

### GitHub Resources
- [.NET Aspire samples](https://github.com/dotnet/aspire-samples)
- [OpenTelemetry .NET](https://github.com/open-telemetry/opentelemetry-dotnet)
