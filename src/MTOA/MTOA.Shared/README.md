# MTOA.Shared

Shared options, configurations, and common utilities for the Multi-Tenancy Orchestration Application.

## Overview

MTOA.Shared contains shared configuration classes, constants, and utility code used across multiple projects in the MTOA solution. This project provides centralized configuration models and common functionality.

## Purpose

This project provides:
- Configuration option classes
- API route name constants
- Common string constants
- Shared utility classes
- Configuration validation

## Project Structure

```
MTOA.Shared/
├── MTOA.Shared.csproj
├── AIOptions.cs              # Azure OpenAI configuration
├── DataOptions.cs            # Database configuration
├── ApiRouteNames.cs          # API route constants
├── AuthApiOptions.cs         # API authentication config
├── CorsOptions.cs            # CORS policy settings
├── EmailOptions.cs           # Email service configuration
├── GeneralStrings.cs         # Common string constants
└── PasswordHash.cs           # Password hashing utilities
```

## Configuration Classes

### AIOptions.cs
Azure OpenAI service configuration.

**Properties**:
```csharp
public class AIOptions
{
    public const string SectionName = "AIOptions";
    
    [Required]
    public string Endpoint { get; set; }
    
    [Required]
    public string ApiKey { get; set; }
    
    [Required]
    public string DeploymentName { get; set; }
}
```

**appsettings.json**:
```json
{
  "AIOptions": {
    "Endpoint": "https://your-openai.openai.azure.com/",
    "ApiKey": "your-api-key",
    "DeploymentName": "gpt-4"
  }
}
```

**Registration**:
```csharp
builder.Services.AddOptions<AIOptions>()
    .Bind(builder.Configuration.GetSection(AIOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

### DataOptions.cs
Database connection and configuration.

**Properties**:
```csharp
public class DataOptions
{
    public const string SectionName = "Data";
    
    [Required]
    public string ConnectionString { get; set; }
    
    public int CommandTimeout { get; set; } = 30;
    public bool EnableRetry { get; set; } = true;
    public int MaxRetryCount { get; set; } = 3;
}
```

**appsettings.json**:
```json
{
  "Data": {
    "ConnectionString": "Server=localhost;Database=MtoaDb;Trusted_Connection=True",
    "CommandTimeout": 30,
    "EnableRetry": true,
    "MaxRetryCount": 3
  }
}
```

**Usage**:
```csharp
public class GroupRepository
{
    private readonly string _connectionString;
    
    public GroupRepository(IOptions<DataOptions> options)
    {
        _connectionString = options.Value.ConnectionString;
    }
}
```

### EmailOptions.cs
Email service configuration.

**Properties**:
```csharp
public class EmailOptions
{
    public const string SectionName = "EmailOptions";
    
    public string SmtpServer { get; set; }
    public int SmtpPort { get; set; }
    public string FromEmail { get; set; }
    public string FromName { get; set; }
    public string ApiKey { get; set; }
}
```

**appsettings.json**:
```json
{
  "EmailOptions": {
    "SmtpServer": "smtp.example.com",
    "SmtpPort": 587,
    "FromEmail": "noreply@example.com",
    "FromName": "MTOA Application"
  }
}
```

### CorsOptions.cs
CORS policy configuration.

**Properties**:
```csharp
public class CorsOptions
{
    public const string SectionName = "Cors";
    
    public string[] AllowedOrigins { get; set; }
    public bool AllowCredentials { get; set; }
}
```

**appsettings.json**:
```json
{
  "Cors": {
    "AllowedOrigins": [
      "https://localhost:7266",
      "https://yourdomain.com"
    ],
    "AllowCredentials": true
  }
}
```

### AuthApiOptions.cs
API authentication configuration.

**Properties**:
```csharp
public class AuthApiOptions
{
    public const string SectionName = "AuthApi";
    
    public string ApiKey { get; set; }
    public bool RequireApiKey { get; set; }
}
```

## Constants

### ApiRouteNames.cs
Centralized API route definitions.

**Constants**:
```csharp
public static class ApiRouteNames
{
    public const string BaseRoute = "/api";
    
    // AI Endpoints
    public const string AIBaseRoute = "/api/ai";
    public const string Recommendations = "recommendations";
    
    // Generation Endpoints
    public const string GenerationBaseRoute = "/api/generation";
    public const string GenerateLinks = "links";
    
    // Group Endpoints
    public const string GroupBaseRoute = "/api/groups";
    public const string GetGroups = "";
    public const string GetGroup = "{id}";
    public const string CreateGroup = "";
    
    // General Endpoints
    public const string GeneralBaseRoute = "/api/general";
    public const string Health = "health";
    
    // Search Endpoints
    public const string SearchBaseRoute = "/api/search";
    public const string SearchAll = "";
    public const string SearchLinks = "links";
}
```

**Usage**:
```csharp
// In API endpoint mappings
app.MapGroup(ApiRouteNames.AIBaseRoute)
   .MapDataRecommendationApis();

app.MapGroup(ApiRouteNames.GroupBaseRoute)
   .MapGroupApis();
```

### GeneralStrings.cs
Common string constants.

**Constants**:
```csharp
public static class GeneralStrings
{
    // CORS Policies
    public const string CorsPolicyFrontEnd = "FrontEndPolicy";
    public const string CorsPolicyAll = "AllowAll";
    
    // Error Messages
    public const string ErrorUnauthorized = "Unauthorized access";
    public const string ErrorNotFound = "Resource not found";
    public const string ErrorValidation = "Validation failed";
    
    // Success Messages
    public const string SuccessCreated = "Created successfully";
    public const string SuccessUpdated = "Updated successfully";
    public const string SuccessDeleted = "Deleted successfully";
}
```

## Utilities

### PasswordHash.cs
Password hashing and verification utilities.

**Methods**:
```csharp
public static class PasswordHash
{
    public static string HashPassword(string password)
    {
        // Implementation using BCrypt or PBKDF2
        return hashedPassword;
    }
    
    public static bool VerifyPassword(string password, string hash)
    {
        // Verify password against hash
        return isValid;
    }
    
    public static string GenerateSalt()
    {
        // Generate cryptographic salt
        return salt;
    }
}
```

**Usage**:
```csharp
// Hash a password
var hashedPassword = PasswordHash.HashPassword("user-password");

// Store hashedPassword in database

// Verify password during login
var isValid = PasswordHash.VerifyPassword(enteredPassword, storedHash);
if (isValid)
{
    // Login successful
}
```

## Validation

### Data Annotations
Configuration classes use data annotations:

```csharp
public class AIOptions
{
    [Required(ErrorMessage = "Azure OpenAI endpoint is required")]
    [Url(ErrorMessage = "Endpoint must be a valid URL")]
    public string Endpoint { get; set; }
    
    [Required(ErrorMessage = "API key is required")]
    [MinLength(10, ErrorMessage = "API key must be at least 10 characters")]
    public string ApiKey { get; set; }
}
```

### Validate on Start
Ensure configuration is valid at application startup:

```csharp
builder.Services.AddOptions<AIOptions>()
    .Bind(builder.Configuration.GetSection(AIOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();  // Fails fast if configuration is invalid
```

## Usage Patterns

### Options Pattern
Access configuration via IOptions:

```csharp
public class MyService
{
    private readonly AIOptions _aiOptions;
    
    public MyService(IOptions<AIOptions> options)
    {
        _aiOptions = options.Value;
    }
    
    public async Task DoSomethingAsync()
    {
        var client = new OpenAIClient(_aiOptions.Endpoint, _aiOptions.ApiKey);
        // ...
    }
}
```

### Options Snapshot
For scoped configuration that can change:

```csharp
public MyService(IOptionsSnapshot<DataOptions> options)
{
    _dataOptions = options.Value;  // Updated per request
}
```

### Options Monitor
For configuration that changes at runtime:

```csharp
public MyService(IOptionsMonitor<DataOptions> options)
{
    _dataOptions = options.CurrentValue;
    
    // React to changes
    options.OnChange(newOptions =>
    {
        _dataOptions = newOptions;
        ReconfigureService();
    });
}
```

## Configuration Sources

### appsettings.json
```json
{
  "AIOptions": { ... },
  "Data": { ... },
  "EmailOptions": { ... }
}
```

### Environment Variables
```bash
export Data__ConnectionString="Server=prod;..."
export AIOptions__ApiKey="prod-key"
```

### User Secrets (Development)
```bash
dotnet user-secrets set "AIOptions:ApiKey" "dev-key"
dotnet user-secrets set "Data:ConnectionString" "dev-connection"
```

### Azure App Configuration
```csharp
builder.Configuration.AddAzureAppConfiguration(options =>
{
    options.Connect(connectionString)
           .Select(KeyFilter.Any, LabelFilter.Null)
           .Select(KeyFilter.Any, Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
});
```

## Security Best Practices

### Sensitive Data
- Never commit secrets to source control
- Use user secrets for development
- Use Azure Key Vault for production
- Rotate keys regularly

### Example with Key Vault
```csharp
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

## Testing

### Mock Options
```csharp
var options = Options.Create(new AIOptions
{
    Endpoint = "https://test.openai.azure.com/",
    ApiKey = "test-key",
    DeploymentName = "test-deployment"
});

var service = new MyService(options);
```

### Test Configuration
```csharp
var configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string>
    {
        ["AIOptions:Endpoint"] = "https://test.com",
        ["AIOptions:ApiKey"] = "test-key",
        ["Data:ConnectionString"] = "test-connection"
    })
    .Build();
```

## Extension Methods

Create extension methods for cleaner registration:

```csharp
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMtoaOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<AIOptions>()
            .Bind(configuration.GetSection(AIOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
            
        services.AddOptions<DataOptions>()
            .Bind(configuration.GetSection(DataOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
            
        return services;
    }
}

// Usage
builder.Services.AddMtoaOptions(builder.Configuration);
```

## Dependencies

Minimal dependencies:
- System.ComponentModel.DataAnnotations (for validation)
- Microsoft.Extensions.Options (for options pattern)

## Related Documentation
- [ServiceDefaults Project](../MTOA.ServiceDefaults/README.md) - Service configuration extensions
- [LinkGenerator API](../MTOA.LinkGenerator.Api/README.md) - API configuration usage
- [Data.SQL Project](../MTOA.Data.SQL/README.md) - DataOptions usage
- [Data.AI Project](../MTOA.Data.AI/README.md) - AIOptions usage
