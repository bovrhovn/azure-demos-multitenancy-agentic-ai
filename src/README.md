# Source Code

This directory contains the source code for different multi-tenancy scenarios and demonstrations.

## Purpose

The src folder contains the application code, including various implementations and examples of multi-tenancy patterns in Azure.

## Structure

### 📁 [MTOA/](./MTOA)
Multi-Tenancy Orchestration Application - A .NET 10.0 solution demonstrating multi-tenancy patterns with AI-powered recommendations. The solution consists of the following projects:

#### Core Application Projects

##### [MTOA.AppHost](./MTOA/MTOA.AppHost/README.md)
.NET Aspire orchestration host for managing the distributed application.
- Configures and coordinates the LinkGenerator web UI and API services
- Manages database connection references and service dependencies
- Sets up health checks and service discovery
- Provides unified development dashboard
- Entry point for running the entire MTOA application

##### [MTOA.LinkGenerator](./MTOA/MTOA.LinkGenerator/README.md)
ASP.NET Core Razor Pages web application providing the user interface.
- User authentication and profile management
- Link creation and organization
- Group management interface
- Category assignment and filtering
- Responsive, modern UI with Bootstrap
- Server-side rendering with Razor Pages

##### [MTOA.LinkGenerator.Api](./MTOA/MTOA.LinkGenerator.Api/README.md)
REST API service providing backend functionality and AI-powered features.
- AI-powered link recommendations using Azure OpenAI
- Link generation and management endpoints
- Group management APIs
- Search functionality across links and groups
- Background job processing with Hangfire
- CORS-enabled for frontend access

#### Data Access Projects

##### [MTOA.Data.SQL](./MTOA/MTOA.Data.SQL/README.md)
SQL Server data access layer using Dapper for efficient database operations.
- Repository implementations for all entities (groups, links, categories)
- Efficient query execution with minimal overhead
- Read and write repository segregation (CQRS-lite pattern)
- Connection string management and database utilities
- Parameterized queries for SQL injection prevention

##### [MTOA.Data.AI](./MTOA/MTOA.Data.AI/README.md)
Azure OpenAI integration service providing AI-powered capabilities.
- DataRecommendationService for intelligent suggestions
- LinkGenerationService for AI-powered content creation
- Custom JSON converters for OpenAI responses
- Integration with GPT-4 and GPT-3.5 models
- Structured response parsing and error handling

#### Shared Libraries

##### [MTOA.Entities](./MTOA/MTOA.Entities/README.md)
Domain entities and data models.
- Core entities: User, Group, LinkItem, Category, AppSettings
- Data transfer objects and operation result models
- AI-related models (LinkGenerationModel)
- Validation attributes and business logic
- Direct mapping to database tables

##### [MTOA.Interfaces](./MTOA/MTOA.Interfaces/README.md)
Interface definitions for repositories and services.
- Repository interfaces (IGroupRepository, ICategoryReadRepository, etc.)
- Service interfaces (IRecommendationService, IEmailService, etc.)
- Separation of read and write operations
- Dependency inversion principle implementation
- Enables testability and flexibility

##### [MTOA.ServiceDefaults](./MTOA/MTOA.ServiceDefaults/README.md)
Shared service configuration and extensions for .NET Aspire applications.
- OpenTelemetry configuration (traces, metrics, logs)
- Health check setup and endpoints
- Service discovery integration
- HTTP client defaults with resilience patterns
- Response compression and caching
- CORS and data service registration helpers

##### [MTOA.Shared](./MTOA/MTOA.Shared/README.md)
Common options, configurations, and utilities.
- Configuration classes: AIOptions, DataOptions, EmailOptions
- API route name constants (ApiRouteNames)
- Common string constants (GeneralStrings)
- Password hashing utilities
- CORS and authentication options

##### [MTOA.GeneralServices](./MTOA/MTOA.GeneralServices/README.md)
General utility services and helpers.
- AcsEmailService for sending emails via Azure Communication Services
- PDF file generation utilities
- Cross-cutting concerns and common operations
- Integration with Azure services

## Architecture

The MTOA application demonstrates a modern multi-tenancy architecture with:
- **Microservices Pattern**: Separate web UI and API services coordinated by .NET Aspire
- **Data Isolation**: SQL Server-based data access with tenant-aware queries
- **AI Integration**: Azure OpenAI for intelligent link recommendations
- **Observability**: OpenTelemetry instrumentation and Azure Monitor integration
- **Service Discovery**: Built-in service discovery using .NET Aspire
- **Repository Pattern**: Clean separation of data access logic
- **Options Pattern**: Type-safe configuration throughout

## Technology Stack

- **.NET 10.0** - Latest .NET runtime
- **.NET Aspire** - Cloud-native orchestration
- **ASP.NET Core** - Web framework for UI and API
- **Razor Pages** - Server-side rendering for web UI
- **Dapper** - Lightweight ORM for database access
- **Azure OpenAI** - AI-powered recommendations (GPT-4/3.5)
- **SQL Server** - Relational database
- **OpenTelemetry** - Distributed tracing and metrics
- **Hangfire** - Background job processing
- **Azure Communication Services** - Email delivery

## Project Dependencies

### Dependency Graph
```
MTOA.AppHost
├─ MTOA.LinkGenerator
│  ├─ MTOA.ServiceDefaults
│  ├─ MTOA.Data.SQL
│  ├─ MTOA.Interfaces
│  ├─ MTOA.Entities
│  ├─ MTOA.Shared
│  └─ MTOA.GeneralServices
└─ MTOA.LinkGenerator.Api
   ├─ MTOA.ServiceDefaults
   ├─ MTOA.Data.SQL
   ├─ MTOA.Data.AI
   ├─ MTOA.Interfaces
   ├─ MTOA.Entities
   ├─ MTOA.Shared
   └─ MTOA.GeneralServices

MTOA.Data.SQL → MTOA.Interfaces, MTOA.Entities, MTOA.Shared
MTOA.Data.AI → MTOA.Interfaces, MTOA.Entities
MTOA.ServiceDefaults → MTOA.Data.SQL, MTOA.Interfaces, MTOA.Shared, MTOA.GeneralServices
```

## Development

### Prerequisites
- .NET 10.0 SDK or later
- SQL Server (local or Azure SQL)
- Azure OpenAI service account
- .NET Aspire workload (`dotnet workload install aspire`)

### Running the Application
```bash
# Navigate to the MTOA solution
cd src/MTOA

# Run the Aspire AppHost (starts all services)
dotnet run --project MTOA.AppHost
```

The Aspire dashboard will open automatically, showing:
- Web UI at https://localhost:7266
- API at https://localhost:54433
- Health checks and telemetry

### Configuration
1. Configure connection strings in `appsettings.json` or user secrets
2. Set up Azure OpenAI credentials in `AIOptions` section
3. (Optional) Configure Azure Communication Services for email
4. Initialize the database using scripts in `/infra/sql/`

### Development Workflow
1. **Start AppHost**: `dotnet run --project MTOA.AppHost`
2. **Access Dashboard**: Opens automatically (typically https://localhost:17XXX)
3. **View Services**: Monitor all services in the dashboard
4. **Make Changes**: Hot reload supported for many changes
5. **View Logs**: All service logs in unified dashboard
6. **Check Health**: Health status visible in dashboard

## Documentation

Each project has comprehensive README documentation:
- Architecture and purpose
- Key components and features
- Configuration and setup
- Usage examples and patterns
- Testing guidelines
- Troubleshooting tips

See individual project README files linked above for detailed documentation.

## Related Documentation
- [Containers Documentation](../containers/README.md) - Docker images and deployment
- [Infrastructure Documentation](../infra/README.md) - Deployment scripts and database setup
- [API Documentation](../docs/api-documentation.md) - API endpoint details
- [Web Documentation](../docs/web-documentation.md) - Web UI documentation
