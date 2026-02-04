# MTOA.TenantPicker

ASP.NET Core Razor Pages application for tenant selection in multi-tenant scenarios.

## Overview

MTOA.TenantPicker is a simple web application that provides a user interface for selecting and switching between different tenants in a multi-tenant environment. This is useful for testing and demonstrating multi-tenancy patterns.

## Purpose

This project provides:
- Tenant selection interface
- Tenant context management
- Simple navigation for multi-tenant demos
- Foundation for tenant-aware applications

## Architecture

```mermaid
graph TB
    subgraph "Tenant Picker Application"
        Browser[Web Browser]
        Pages[Razor Pages]
        TenantContext[Tenant Context]
    end
    
    subgraph "Multi-Tenant System"
        Tenant1[Tenant 1<br/>Database/Resources]
        Tenant2[Tenant 2<br/>Database/Resources]
        Tenant3[Tenant 3<br/>Database/Resources]
    end
    
    Browser --> Pages
    Pages --> TenantContext
    TenantContext -.selects.-> Tenant1
    TenantContext -.selects.-> Tenant2
    TenantContext -.selects.-> Tenant3
    
    style Browser fill:#e1f5ff
    style Pages fill:#e1ffe1
    style TenantContext fill:#ffe1ff
```

## Project Structure

```
MTOA.TenantPicker/
├── Program.cs                          # Application entry point
├── MTOA.TenantPicker.csproj           # Project file
├── appsettings.json                   # Configuration
├── appsettings.Development.json       # Development settings
├── Pages/                             # Razor Pages
│   ├── Index.cshtml                   # Main tenant picker page
│   └── Shared/                        # Shared layouts
└── wwwroot/                           # Static files
    ├── css/
    ├── js/
    └── lib/
```

## Features

### Tenant Selection
- List available tenants
- Select active tenant
- Store tenant context
- Switch between tenants

### User Interface
- Clean, simple design
- Responsive layout
- Easy tenant identification
- Quick switching

## Configuration

### appsettings.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

## Running the Application

### Standalone
```bash
cd src/MTOA/MTOA.TenantPicker
dotnet run
```

### Access Points
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001

## Use Cases

### Development and Testing
- Test tenant-specific functionality
- Verify data isolation
- Debug tenant-aware features
- Demo multi-tenancy patterns

### Demonstrations
- Show multi-tenant capabilities
- Switch between tenant contexts
- Illustrate data separation
- Present tenant-specific features

## Integration

This application can be integrated with:
- MTOA.LinkGenerator for tenant-aware link management
- MTOA.Agents.Helpers for tenant factory patterns
- Custom multi-tenant applications

## Multi-Tenancy Patterns

This application demonstrates:
- Tenant identification
- Context switching
- Tenant isolation principles
- User experience in multi-tenant systems

## Related Documentation
- [Source Code README](../README.md)
- [Agents Helpers](../MTOA.Agents.Helpers/README.md)

## Microsoft Documentation Resources

### Multi-Tenancy
- [Multi-tenant applications in Azure](https://learn.microsoft.com/azure/architecture/guide/multitenant/overview)
- [Considerations for multitenant solutions](https://learn.microsoft.com/azure/architecture/guide/multitenant/considerations/overview)
- [Tenant isolation approaches](https://learn.microsoft.com/azure/architecture/guide/multitenant/approaches/tenant-isolation-overview)

### ASP.NET Core
- [Razor Pages in ASP.NET Core](https://learn.microsoft.com/aspnet/core/razor-pages/)
- [ASP.NET Core overview](https://learn.microsoft.com/aspnet/core/introduction-to-aspnet-core)

### Design Patterns
- [Multi-tenant SaaS patterns](https://learn.microsoft.com/azure/azure-sql/database/saas-tenancy-app-design-patterns)
- [Tenant identification strategies](https://learn.microsoft.com/azure/architecture/guide/multitenant/considerations/tenant-lifecycle)
