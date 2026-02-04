# MTOA.LinkGenerator

ASP.NET Core Razor Pages web application providing the user interface for the Multi-Tenancy Orchestration Application.

## Overview

MTOA.LinkGenerator is the frontend web application that provides a user-friendly interface for managing links, groups, and categories. It uses Razor Pages for server-side rendering and integrates with the LinkGenerator API for advanced features.

## Purpose

This web application provides:
- User authentication and profile management
- Link creation and organization
- Group management interface
- Category assignment
- Integration with AI-powered recommendations (via API)
- Responsive, modern user interface

## Key Components

### Program.cs
Main application configuration including:
- Kestrel web server configuration
- Service defaults (health checks, telemetry)
- Data services for frontend and backend
- Cookie-based authentication
- Razor Pages with custom routing
- Static file serving

### Pages Structure
```
Pages/
├── Starter/
│   └── Index.cshtml           # Landing page (default route: /)
├── Profile/
│   ├── Login.cshtml           # User login
│   ├── Register.cshtml        # User registration
│   └── Manage.cshtml          # Profile management
├── Groups/
│   ├── Index.cshtml           # List groups
│   ├── Create.cshtml          # Create new group
│   ├── Edit.cshtml            # Edit group
│   └── Details.cshtml         # Group details
├── Links/
│   ├── Index.cshtml           # List links
│   ├── Create.cshtml          # Create link
│   ├── Edit.cshtml            # Edit link
│   └── Details.cshtml         # Link details
└── Categories/
    ├── Index.cshtml           # List categories
    └── Manage.cshtml          # Manage categories
```

### Models
User-facing view models and DTOs for form binding and display

### Helpers
Utility classes and extension methods for common operations

### User Directory
Contains `UserDataContext.cs` for managing current user context

### wwwroot
Static files:
- `css/`: Stylesheets
- `js/`: JavaScript files
- `lib/`: Client-side libraries
- `images/`: Images and icons

## Project Structure

```
MTOA.LinkGenerator/
├── Program.cs                      # Application entry point
├── MTOA.LinkGenerator.csproj       # Project file
├── appsettings.json                # Configuration
├── appsettings.Development.json    # Development settings
├── Pages/                          # Razor Pages
│   ├── Starter/                    # Home pages
│   ├── Profile/                    # Authentication
│   ├── Groups/                     # Group management
│   ├── Links/                      # Link management
│   ├── Categories/                 # Category management
│   ├── Shared/                     # Shared layouts
│   │   ├── _Layout.cshtml          # Main layout
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── _ViewStart.cshtml           # View defaults
│   └── _ViewImports.cshtml         # Global imports
├── Models/                         # View models
├── Helpers/                        # Helper classes
├── User/                           # User context
│   └── UserDataContext.cs
├── Properties/
│   └── launchSettings.json         # Launch profiles
└── wwwroot/                        # Static files
    ├── css/
    ├── js/
    ├── lib/
    └── images/
```

## Dependencies

### Internal Projects
- **MTOA.ServiceDefaults**: Service configuration and extensions
- **MTOA.Data.SQL**: SQL Server data access layer
- **MTOA.Interfaces**: Repository and service interfaces
- **MTOA.Entities**: Domain models
- **MTOA.Shared**: Shared options and configurations
- **MTOA.GeneralServices**: Utility services

### Key Features
- ASP.NET Core Razor Pages
- Cookie-based authentication
- Static file serving
- Form validation
- Responsive design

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
  }
}
```

### Environment Variables
- `Data__ConnectionString`: SQL Server connection string
- `ASPNETCORE_ENVIRONMENT`: Environment name
- `Authentication__Cookie__LoginPath`: Custom login path

### User Secrets (Development)
```bash
cd MTOA.LinkGenerator
dotnet user-secrets set "Data:ConnectionString" "your-connection"
```

## Running the Application

### Standalone
```bash
cd src/MTOA/MTOA.LinkGenerator
dotnet run
```

### Via Aspire (Recommended)
```bash
cd src/MTOA
dotnet run --project MTOA.AppHost
```

### Access Points
- **HTTPS**: https://localhost:7266
- **HTTP**: http://localhost:7265
- **Health Check**: https://localhost:7266/health

## Features

### Authentication
- **Cookie-based**: Secure, server-side sessions
- **Login Path**: `/Profile/Login`
- **Registration**: User self-registration
- **Authorization**: Protected pages require login

### User Interface
- **Responsive Design**: Works on mobile, tablet, desktop
- **Bootstrap**: Modern UI components
- **Client-side Validation**: Immediate feedback
- **Server-side Validation**: Data integrity
- **AJAX Support**: Dynamic updates without page reload

### Link Management
- Create, edit, delete links
- Organize links into groups
- Assign categories
- Search and filter
- Bulk operations

### Group Organization
- Create named groups
- Add descriptions
- Public/private visibility
- Link multiple items to groups
- Category associations

### Category System
- Predefined and custom categories
- Multi-category assignment
- Filter by category
- Visual organization

## Page Routes

| Page | Route | Purpose |
|------|-------|---------|
| Home | `/` | Landing page (Starter/Index) |
| Login | `/Profile/Login` | User authentication |
| Register | `/Profile/Register` | New user signup |
| Groups | `/Groups` | List all groups |
| Create Group | `/Groups/Create` | New group form |
| Links | `/Links` | List all links |
| Create Link | `/Links/Create` | New link form |
| Categories | `/Categories` | Category management |

## Development

### Hot Reload
Supports hot reload for Razor Pages:
```bash
dotnet watch --project MTOA.LinkGenerator
```

### Layout Structure
- `_Layout.cshtml`: Main layout with navigation
- `_ViewStart.cshtml`: Sets default layout
- `_ViewImports.cshtml`: Global using statements and tag helpers

### Tag Helpers
Built-in ASP.NET Core tag helpers:
- `asp-page`: Page routing
- `asp-for`: Model binding
- `asp-validation-for`: Validation messages
- `asp-antiforgery`: CSRF protection

## Static Files

### CSS
- Bootstrap for styling
- Custom stylesheets for branding
- Responsive design rules

### JavaScript
- jQuery for DOM manipulation
- Bootstrap JS for components
- Validation scripts
- Custom application logic

### Images
- Logo and branding
- Icons and graphics
- User-uploaded content (if applicable)

## Security

### Authentication
- Cookie-based with secure defaults
- HTTPS redirection in production
- Anti-forgery tokens on forms
- Password hashing via built-in Identity

### Authorization
- Page-level authorization attributes
- Redirect to login for protected pages
- User context isolation

### Best Practices
- Server header disabled
- HTTPS enforced
- Input validation
- Output encoding (automatic in Razor)
- CSRF protection

## User Experience

### Navigation
- Top navigation bar with main menu
- Breadcrumbs for current location
- Quick actions and shortcuts
- User profile dropdown

### Forms
- Clear labels and instructions
- Client-side validation
- Server-side validation
- Error messages
- Success notifications

### Responsive Design
- Mobile-first approach
- Breakpoints for different screen sizes
- Touch-friendly interface
- Optimized performance

## Integration with API

The web application can integrate with MTOA.LinkGenerator.Api for:
- AI-powered recommendations
- Advanced search
- Background processing
- External integrations

API client configuration:
```csharp
// In Program.cs or services
builder.Services.AddHttpClient("LinkGeneratorApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:54433");
});
```

## Testing

### Manual Testing
1. Run the application
2. Navigate through pages
3. Test form submissions
4. Verify authentication flow
5. Check responsive design

### Browser Testing
- Chrome/Edge
- Firefox
- Safari
- Mobile browsers

## Deployment

### Container
```bash
docker build -t mtoa-web -f containers/WebImage src/MTOA
docker run -p 7266:8080 -e Data__ConnectionString="..." mtoa-web
```

### Azure App Service
```bash
az webapp up --name mtoa-web --resource-group your-rg
```

### Azure Container Apps
```bash
az containerapp create \
  --name mtoa-web \
  --resource-group your-rg \
  --image your-acr.azurecr.io/mtoa/web:latest \
  --target-port 8080 \
  --ingress external
```

## Troubleshooting

### Common Issues

**Authentication Not Working**
- Check cookie settings
- Verify HTTPS is enabled
- Check login path configuration

**Database Connection Failed**
- Verify connection string
- Ensure SQL Server is running
- Check firewall rules

**Static Files Not Loading**
- Verify `UseStaticFiles()` is called
- Check wwwroot folder exists
- Inspect browser console for errors

**Page Not Found**
- Check routing configuration
- Verify page file exists
- Review convention configuration

## Performance

### Optimizations
- Response caching where appropriate
- Static file compression
- Minified CSS/JS in production
- Compiled Razor views
- Connection pooling

### Monitoring
- Health checks via `/health`
- OpenTelemetry integration
- Application Insights (when configured)
- Custom metrics

## Related Documentation
- [Web UI Documentation](../../../docs/web-documentation.md)
- [Source Code README](../README.md)
- [LinkGenerator API](../MTOA.LinkGenerator.Api/README.md)
- [ServiceDefaults](../MTOA.ServiceDefaults/README.md)
