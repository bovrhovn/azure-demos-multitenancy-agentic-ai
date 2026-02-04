# Web Application Documentation - MTOA.LinkGenerator

## Overview

The **MTOA.LinkGenerator** is an ASP.NET Core Razor Pages web application that provides a user-facing interface for managing links and groups in the Multi-Tenancy Orchestration Application. It features cookie-based authentication, Vue.js-powered UI components with Vuetify, and integration with the backend API for AI-powered recommendations.

## Technology Stack

- **Framework**: ASP.NET Core Razor Pages (.NET 10.0)
- **Authentication**: Cookie Authentication
- **Frontend**: Vue.js 3 with Vuetify 3
- **Data Access**: Dapper ORM with SQL Server
- **Observability**: OpenTelemetry with Azure Monitor
- **Architecture**: Microservices pattern with .NET Aspire orchestration

## Project Structure

```
MTOA.LinkGenerator/
├── Pages/
│   ├── Profile/        # User authentication pages (Login, Logout, My Profile)
│   ├── Links/          # Link management pages
│   ├── Starter/        # Home page
│   ├── Info/           # Information pages (Privacy)
│   └── Shared/         # Shared layouts and partials
├── User/               # User context and view models
├── Helpers/            # Helper classes and utilities
├── wwwroot/            # Static files (CSS, JS, images)
├── Program.cs          # Application entry point
└── appsettings.json    # Configuration
```

## Application Entry Point

**File**: [`src/MTOA/MTOA.LinkGenerator/Program.cs`](../src/MTOA/MTOA.LinkGenerator/Program.cs)

### Service Configuration

```csharp
builder.AddServiceDefaults();              // OpenTelemetry, health checks, service discovery
builder.AddOptionsDefault();               // Configuration options validation
builder.AddDataServicesDefault();          // Database connections and repositories
builder.AddDataServicesForFrontend();      // Frontend-specific data services
```

### Authentication Setup

Cookie-based authentication with custom login path:

```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = new PathString("/Profile/Login"));
```

**Key Features**:
- Cookie-based session management
- Automatic redirect to `/Profile/Login` for unauthenticated users
- Claims-based identity using `ClaimsIdentity`
- Secure cookie storage with server-side validation

### User Context Service

```csharp
builder.Services.AddScoped<IUserDataContext, UserDataContext>();
```

Provides current user information throughout the application via dependency injection.

### Razor Pages Configuration

```csharp
builder.Services.AddRazorPages().AddRazorPagesOptions(options =>
    options.Conventions.AddPageRoute("/Starter/Index", ""));
```

- **Default Route**: `/Starter/Index` mapped to root URL (`/`)
- **Page Conventions**: Automatic routing based on folder structure

### TempData Provider

```csharp
builder.Services.AddSingleton<ITempDataProvider, CookieTempDataProvider>();
```

Uses cookies for temporary data storage (used for flash messages).

### Middleware Pipeline

1. **HTTPS Redirection**: Forces HTTPS for all requests
2. **Routing**: Maps incoming requests to Razor pages
3. **Authorization**: Validates authentication cookies and enforces `[Authorize]` attributes
4. **Static Files**: Serves CSS, JS, images from `wwwroot`
5. **Razor Pages**: Processes Razor page requests

## Page Structure

### 1. Starter Pages

**Location**: [`src/MTOA/MTOA.LinkGenerator/Pages/Starter/`](../src/MTOA/MTOA.LinkGenerator/Pages/Starter/)

#### Index (Home Page)

**Route**: `/` (root)

**File**: `Index.cshtml` / `Index.cshtml.cs`

**Purpose**: Landing page for the application

**Access**: Public (no `[Authorize]` attribute)

**Features**:
- Displays welcome message
- Links to login/register
- Overview of application features

### 2. Profile Pages

**Location**: [`src/MTOA/MTOA.LinkGenerator/Pages/Profile/`](../src/MTOA/MTOA.LinkGenerator/Pages/Profile/)

#### Login Page

**Route**: `/Profile/Login`

**File**: [`Login.cshtml.cs`](../src/MTOA/MTOA.LinkGenerator/Pages/Profile/Login.cshtml.cs)

**Access**: `[AllowAnonymous]` - Public access

**Page Model**: `LoginPageModel`

**Properties**:
- `LoginModel` (BindProperty): Contains email and password
- `ReturnUrl` (BindProperty, SupportsGet): Redirect URL after successful login

**Methods**:

1. **OnGet()**: Displays the login form
   ```csharp
   public void OnGet()
   ```

2. **OnPostAsync()**: Processes login submission
   ```csharp
   public async Task<IActionResult> OnPostAsync()
   ```

**Login Flow**:
1. Validates email and password are not empty
2. Calls `userService.LoginWithEmailAsync(email, password)`
3. If successful:
   - Generates claims from user data
   - Signs in user with cookie authentication
   - Redirects to `ReturnUrl` or `/Starter/Index`
4. If failed:
   - Displays error message via TempData
   - Returns to login page

**Form Model**: [`LoginViewModel`](../src/MTOA/MTOA.LinkGenerator/User/LoginViewModel.cs)
```csharp
public class LoginViewModel
{
    public string Email { get; set; }
    public string Password { get; set; }
}
```

#### Logout Page

**Route**: `/Profile/Logout`

**File**: [`Logout.cshtml.cs`](../src/MTOA/MTOA.LinkGenerator/Pages/Profile/Logout.cshtml.cs)

**Access**: `[Authorize]` - Requires authentication

**Purpose**: Logs out the current user and redirects to home page

**Implementation**:
```csharp
public async Task<IActionResult> OnGetAsync()
{
    await userDataContext.LogOutAsync();
    return RedirectToPage("/Starter/Index");
}
```

#### My Profile Page

**Route**: `/Profile/My`

**File**: [`My.cshtml.cs`](../src/MTOA/MTOA.LinkGenerator/Pages/Profile/My.cshtml.cs)

**Access**: `[Authorize]` - Requires authentication

**Purpose**: Displays and manages current user's profile information

**Features**:
- View user details
- Update profile settings
- Manage user preferences

### 3. Links Pages

**Location**: [`src/MTOA/MTOA.LinkGenerator/Pages/Links/`](../src/MTOA/MTOA.LinkGenerator/Pages/Links/)

#### Links Index Page

**Route**: `/Links`

**File**: [`Index.cshtml.cs`](../src/MTOA/MTOA.LinkGenerator/Pages/Links/Index.cshtml.cs)

**Access**: `[Authorize]` - Requires authentication

**Page Model**: `IndexPageModel`

**Purpose**: Main page for managing user's links and groups

**Features**:
- List all user groups
- Create new groups
- Add links to groups
- Edit/delete links
- AI-powered link recommendations
- Category-based organization

**Implementation**:
```csharp
[Authorize]
public class IndexPageModel(ILogger<IndexPageModel> logger) : PageModel
{
    public void OnGet()
    {
        logger.LogInformation("Links Index Page accessed at {Time}.", DateTime.UtcNow);
    }
}
```

**Frontend Integration**:
- Uses Vue.js for interactive UI
- Calls backend API for AI recommendations
- Real-time link management without page refresh

### 4. Info Pages

**Location**: [`src/MTOA/MTOA.LinkGenerator/Pages/Info/`](../src/MTOA/MTOA.LinkGenerator/Pages/Info/)

#### Privacy Page

**Route**: `/Info/Privacy`

**File**: [`Privacy.cshtml.cs`](../src/MTOA/MTOA.LinkGenerator/Pages/Info/Privacy.cshtml.cs)

**Access**: Public

**Purpose**: Displays privacy policy and data handling information

### 5. Shared Components

**Location**: [`src/MTOA/MTOA.LinkGenerator/Pages/Shared/`](../src/MTOA/MTOA.LinkGenerator/Pages/Shared/)

#### _Layout.cshtml

**File**: [`_Layout.cshtml`](../src/MTOA/MTOA.LinkGenerator/Pages/Shared/_Layout.cshtml)

**Purpose**: Main layout template for all pages

**Features**:
- Navigation bar with authentication-aware menu
- Footer with links
- Container for page content
- Includes scripts and styles

#### _VueJs.cshtml

**File**: [`_VueJs.cshtml`](../src/MTOA/MTOA.LinkGenerator/Pages/Shared/_VueJs.cshtml)

**Purpose**: Vue.js 3 CDN includes

**Contents**:
- Vue.js 3 core library
- Vue Router (if used)
- Axios for HTTP requests

#### _Vuetify.cshtml

**File**: [`_Vuetify.cshtml`](../src/MTOA/MTOA.LinkGenerator/Pages/Shared/_Vuetify.cshtml)

**Purpose**: Vuetify 3 JavaScript includes

#### _VuetifyStyles.cshtml

**File**: [`_VuetifyStyles.cshtml`](../src/MTOA/MTOA.LinkGenerator/Pages/Shared/_VuetifyStyles.cshtml)

**Purpose**: Vuetify 3 CSS styles and Material Design Icons

#### _ViewImports.cshtml

**File**: [`_ViewImports.cshtml`](../src/MTOA/MTOA.LinkGenerator/Pages/_ViewImports.cshtml)

**Purpose**: Global namespace imports for all Razor pages

**Common Imports**:
```cshtml
@using MTOA.LinkGenerator
@using MTOA.LinkGenerator.User
@using MTOA.Entities
@namespace MTOA.LinkGenerator.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

#### _ViewStart.cshtml

**File**: [`_ViewStart.cshtml`](../src/MTOA/MTOA.LinkGenerator/Pages/_ViewStart.cshtml)

**Purpose**: Sets default layout for all pages

```cshtml
@{
    Layout = "_Layout";
}
```

## User Management

### User Context

**File**: [`src/MTOA/MTOA.LinkGenerator/User/UserDataContext.cs`](../src/MTOA/MTOA.LinkGenerator/User/UserDataContext.cs)

**Interface**: [`IUserDataContext`](../src/MTOA/MTOA.LinkGenerator/User/IUserDataContext.cs)

**Purpose**: Provides access to current user information and authentication operations

**Methods**:

1. **GetCurrentUser()**: Retrieves current authenticated user
   ```csharp
   public UserViewModel GetCurrentUser()
   {
       var httpContextUser = httpContextAccessor.HttpContext?.User!;
       return new UserViewModel
       {
           UserId = httpContextUser.FindFirst(ClaimTypes.NameIdentifier)!.Value,
           Email = httpContextUser.FindFirst(ClaimTypes.Email)!.Value
       };
   }
   ```

2. **LogOutAsync()**: Signs out the current user
   ```csharp
   public Task LogOutAsync() => 
       httpContextAccessor.HttpContext?.SignOutAsync() ?? Task.CompletedTask;
   ```

### User View Models

**Location**: [`src/MTOA/MTOA.LinkGenerator/User/`](../src/MTOA/MTOA.LinkGenerator/User/)

#### UserViewModel

**File**: [`UserViewModel.cs`](../src/MTOA/MTOA.LinkGenerator/User/UserViewModel.cs)

**Purpose**: Represents the current authenticated user

**Properties**:
```csharp
public class UserViewModel
{
    public string UserId { get; set; }
    public string Email { get; set; }
}
```

#### LoginViewModel

**File**: [`LoginViewModel.cs`](../src/MTOA/MTOA.LinkGenerator/User/LoginViewModel.cs)

**Purpose**: Form model for login page

**Properties**:
```csharp
public class LoginViewModel
{
    public string Email { get; set; }
    public string Password { get; set; }
}
```

### User Data Context Extensions

**File**: [`UserDataContextExtensions.cs`](../src/MTOA/MTOA.LinkGenerator/User/UserDataContextExtensions.cs)

**Purpose**: Extension methods for generating claims from user entities

**Example**:
```csharp
public static ClaimsIdentity GenerateClaims(this PhraseUser user)
{
    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.UserId),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Name, user.FullName)
    };
    return new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
}
```

## Data Services (Frontend-Specific)

### Frontend Data Services Registration

**File**: [`src/MTOA/MTOA.ServiceDefaults/ServiceDefaultsExtensions.cs`](../src/MTOA/MTOA.ServiceDefaults/ServiceDefaultsExtensions.cs)

```csharp
public TBuilder AddDataServicesForFrontend()
{
    var dataOptions = builder.Configuration.GetSection(DataOptions.SectionName).Get<DataOptions>()!;
    if (DataSourceService.From(dataOptions.DataSource) == DataSourceService.Default)
    {
        builder.Services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
        builder.Services.AddScoped<IUserService, PhraseUserService>();
    }
    else
    {
        throw new NotSupportedException("Services are not implemented");
    }
    return builder;
}
```

### User Service

**Implementation**: [`src/MTOA/MTOA.Data.SQL/General/PhraseUserService.cs`](../src/MTOA/MTOA.Data.SQL/General/PhraseUserService.cs)

**Interface**: [`IUserService`](../src/MTOA/MTOA.Interfaces/General/IUserService.cs)

**Purpose**: Handles user authentication and management

**Key Methods**:

1. **LoginWithEmailAsync(email, password)**: Authenticates user with email and password
   - Hashes password using `PasswordHash` utility
   - Queries database for matching user
   - Returns `ReturnObject<PhraseUser>` with user data or error message

2. **AddAsync(user)**: Creates new user account
   - Validates email doesn't already exist
   - Hashes password before storage
   - Inserts user into database

3. **ExistsAsync(email)**: Checks if user exists by email

4. **GetByPhraseAsync(phrase)**: Retrieves user by custom phrase (alternative auth)

### Category Read Repository

**Implementation**: [`src/MTOA/MTOA.Data.SQL/Read/CategoryReadRepository.cs`](../src/MTOA/MTOA.Data.SQL/Read/CategoryReadRepository.cs)

**Interface**: [`ICategoryReadRepository`](../src/MTOA/MTOA.Interfaces/Read/ICategoryReadRepository.cs)

**Purpose**: Read-only access to categories

**Key Methods**:
- `GetAsync()`: Returns all categories
- `SearchAsync(searchTerm)`: Searches categories by name

## Helper Classes

### StringHelper

**File**: [`src/MTOA/MTOA.LinkGenerator/Helpers/StringHelper.cs`](../src/MTOA/MTOA.LinkGenerator/Helpers/StringHelper.cs)

**Purpose**: Constants for TempData keys and common strings

**Example**:
```csharp
public static class StringHelper
{
    public const string MessageInfo = "MessageInfo";
    public const string MessageSuccess = "MessageSuccess";
    public const string MessageError = "MessageError";
}
```

**Usage**:
```csharp
TempData[StringHelper.MessageInfo] = "Invalid login attempt";
```

## Frontend Components

### Vue.js Integration

The application uses Vue.js 3 for interactive UI components:

**Features**:
- Reactive data binding
- Component-based architecture
- Single-page application feel within Razor Pages

**Example Usage** (in Razor page):
```html
<div id="app">
    <v-app>
        <v-container>
            <!-- Vue/Vuetify components -->
        </v-container>
    </v-app>
</div>

<script>
    const { createApp } = Vue;
    const { createVuetify } = Vuetify;
    
    createApp({
        data() {
            return {
                links: [],
                categories: []
            };
        },
        methods: {
            async loadRecommendations() {
                const response = await fetch('/api/ai/recommendations?category=Cloud');
                this.categories = await response.json();
            }
        }
    }).use(createVuetify()).mount('#app');
</script>
```

### Vuetify 3 Components

Material Design components available:
- **v-app**: Root application component
- **v-container**: Responsive container
- **v-card**: Material card component
- **v-btn**: Material button
- **v-text-field**: Material text input
- **v-list**: Material list component
- **v-dialog**: Modal dialogs
- **v-snackbar**: Toast notifications

### API Integration

Frontend communicates with backend API:

```javascript
// Get category recommendations
async function getRecommendations(category) {
    const response = await fetch(
        `/api/ai/recommendations?category=${encodeURIComponent(category)}`
    );
    return await response.json();
}

// Generate links
async function generateLinks(category, topics) {
    const response = await fetch('/api/generation/links', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ category, topics })
    });
    return await response.json();
}
```

## Authentication Flow

### Login Process

1. **User navigates to protected page** → Redirected to `/Profile/Login?ReturnUrl={page}`
2. **User enters credentials** → Form POST to `/Profile/Login`
3. **Server validates credentials** → `userService.LoginWithEmailAsync()`
4. **If successful**:
   - Generate claims from user data
   - Create authentication cookie
   - Redirect to `ReturnUrl` or home page
5. **If failed**:
   - Display error message
   - Remain on login page

### Claims Structure

```csharp
new Claim(ClaimTypes.NameIdentifier, userId)  // User ID
new Claim(ClaimTypes.Email, email)            // Email address
new Claim(ClaimTypes.Name, fullName)          // Full name
```

### Authorization Attributes

- **`[Authorize]`**: Requires authenticated user
- **`[AllowAnonymous]`**: Allows anonymous access (overrides global authorization)

**Example**:
```csharp
[Authorize]
public class IndexPageModel : PageModel
{
    // Requires logged-in user
}

[AllowAnonymous]
public class LoginPageModel : PageModel
{
    // Accessible without login
}
```

## Static Files

### wwwroot Structure

```
wwwroot/
├── css/              # Custom stylesheets
├── js/               # Custom JavaScript
├── images/           # Images and icons
├── lib/              # Third-party libraries (if not using CDN)
│   └── jquery-validation/
└── favicon.ico       # Site icon
```

### Custom CSS and JavaScript

Place custom files in `wwwroot/css/` and `wwwroot/js/`, then reference in layout:

```html
<link rel="stylesheet" href="~/css/site.css" />
<script src="~/js/site.js"></script>
```

## Configuration

### appsettings.json

**File**: [`src/MTOA/MTOA.LinkGenerator/appsettings.json`](../src/MTOA/MTOA.LinkGenerator/appsettings.json)

**Configuration Sections**:

1. **Logging**: Log levels and providers
   ```json
   {
     "Logging": {
       "LogLevel": {
         "Default": "Information",
         "Microsoft.AspNetCore": "Warning"
       }
     }
   }
   ```

2. **Data**: Database connection
   ```json
   {
     "Data": {
       "ConnectionString": "Server=localhost;Database=MTOADb;Integrated Security=true;",
       "DataSource": "sql-local"
     }
   }
   ```

3. **AllowedHosts**: Allowed hostnames
   ```json
   {
     "AllowedHosts": "*"
   }
   ```

### Development Settings

**File**: [`appsettings.Development.json`](../src/MTOA/MTOA.LinkGenerator/appsettings.Development.json)

Development-specific overrides:
- Detailed logging
- Local database connections
- Debug-friendly settings

## Security Features

### 1. Server Header Removal

```csharp
builder.WebHost.ConfigureKestrel(settings => settings.AddServerHeader = false);
```

Hides server version information from HTTP responses.

### 2. HTTPS Redirection

```csharp
app.UseHttpsRedirection();
```

Forces all HTTP requests to redirect to HTTPS.

### 3. Cookie Security

- **HttpOnly**: Cookies not accessible via JavaScript
- **Secure**: Cookies only transmitted over HTTPS (in production)
- **SameSite**: CSRF protection

### 4. Authorization

- Protected pages require `[Authorize]` attribute
- Authentication state validated on each request
- Claims-based authorization support

### 5. Password Security

**File**: [`src/MTOA/MTOA.Shared/PasswordHash.cs`](../src/MTOA/MTOA.Shared/PasswordHash.cs)

Uses secure hashing for password storage:
- Salted hash generation
- Secure comparison to prevent timing attacks
- Industry-standard hashing algorithms

## Logging and Monitoring

### Logging

Structured logging throughout the application:

```csharp
logger.LogInformation("User {Email} logged in successfully", email);
logger.LogWarning("Login failed for {Email}: {ErrorMessage}", email, message);
logger.LogError(exception, "Error processing request");
```

### Log Levels

- **Information**: Normal operations, user actions
- **Warning**: Failed login attempts, validation errors
- **Error**: Exceptions, critical failures
- **Debug**: Detailed debugging (development only)

### OpenTelemetry Integration

Inherited from `ServiceDefaults`:
- Request tracing
- Performance metrics
- Distributed tracing across services
- Azure Monitor integration (production)

## Error Handling

### Error Page

**File**: [`src/MTOA/MTOA.LinkGenerator/Pages/Error.cshtml`](../src/MTOA/MTOA.LinkGenerator/Pages/Error.cshtml)

**Purpose**: Displays user-friendly error messages

**Features**:
- Request ID for troubleshooting
- Generic error message (no sensitive details)
- Development mode shows detailed errors

### TempData Messages

Flash messages for user feedback:

```csharp
TempData[StringHelper.MessageSuccess] = "Operation successful!";
TempData[StringHelper.MessageError] = "An error occurred.";
TempData[StringHelper.MessageInfo] = "Information message.";
```

Display in Razor page:
```cshtml
@if (TempData[StringHelper.MessageInfo] != null)
{
    <div class="alert alert-info">@TempData[StringHelper.MessageInfo]</div>
}
```

## Development and Testing

### Running the Web Application

1. **Via .NET Aspire AppHost** (recommended):
   ```bash
   cd src/MTOA/MTOA.AppHost
   dotnet run
   ```
   Access via Aspire dashboard: `https://localhost:7000`

2. **Direct Run**:
   ```bash
   cd src/MTOA/MTOA.LinkGenerator
   dotnet run
   ```
   Access at: `https://localhost:7001` (or configured port)

### Hot Reload

.NET Hot Reload is enabled for rapid development:
```bash
dotnet watch run
```

Changes to Razor pages, CSS, and C# code reload automatically.

### Browser DevTools

Use browser developer tools for Vue.js debugging:
- Vue DevTools extension for component inspection
- Network tab for API calls
- Console for JavaScript errors

## Performance Considerations

### Response Compression

GZIP compression enabled via `ServiceDefaults`:
```csharp
builder.Services.AddResponseCompression(options => 
    options.Providers.Add<GzipCompressionProvider>());
```

### Caching

Memory cache available via dependency injection:
```csharp
builder.Services.AddMemoryCache();
```

### Static File Caching

Static files cached by browser with appropriate headers.

## Additional Resources

- [Entity Models Documentation](./database-documentation.md#entity-models)
- [Database Schema](./database-documentation.md)
- [API Documentation](./api-documentation.md)
- [ASP.NET Core Razor Pages Documentation](https://learn.microsoft.com/aspnet/core/razor-pages/)
- [Vue.js 3 Documentation](https://vuejs.org/)
- [Vuetify 3 Documentation](https://vuetifyjs.com/)
- [Cookie Authentication in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/cookie)

## Page Summary

| Route | File | Access | Purpose |
|-------|------|--------|---------|
| `/` | `Starter/Index.cshtml` | Public | Home page |
| `/Profile/Login` | `Profile/Login.cshtml` | Public | User login |
| `/Profile/Logout` | `Profile/Logout.cshtml` | Authenticated | User logout |
| `/Profile/My` | `Profile/My.cshtml` | Authenticated | User profile |
| `/Links` | `Links/Index.cshtml` | Authenticated | Link management |
| `/Info/Privacy` | `Info/Privacy.cshtml` | Public | Privacy policy |
| `/Error` | `Error.cshtml` | Public | Error page |
