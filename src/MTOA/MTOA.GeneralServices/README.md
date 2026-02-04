# MTOA.GeneralServices

General utility services for the Multi-Tenancy Orchestration Application.

## Overview

MTOA.GeneralServices provides utility services and helper functionality used across the MTOA application. This includes email services, PDF generation, and other common operations that don't fit into specific domain categories.

## Purpose

This project provides:
- Email sending capabilities using Azure Communication Services
- PDF file generation
- General utility services
- Cross-cutting concerns

## Project Structure

```
MTOA.GeneralServices/
├── MTOA.GeneralServices.csproj
├── AcsEmailService.cs         # Azure Communication Services email
└── PdfFileGeneration.cs       # PDF generation utilities
```

## Services

### Service Integration Architecture

```mermaid
graph TB
    subgraph "MTOA.GeneralServices"
        AcsEmailSvc[AcsEmailService<br/>IEmailService]
        PdfGen[PdfFileGeneration<br/>PDF Utilities]
    end
    
    subgraph "Configuration"
        EmailOptions[EmailOptions<br/>FromEmail<br/>ConnectionString]
    end
    
    subgraph "Azure Communication Services"
        EmailClient[EmailClient SDK]
        ACS[Azure Communication<br/>Services]
        
        AcsEmailSvc --> EmailOptions
        AcsEmailSvc --> EmailClient
        EmailClient --> ACS
    end
    
    subgraph "Application Layer"
        API[LinkGenerator.Api]
        Web[LinkGenerator Web]
        
        API --> AcsEmailSvc
        Web --> AcsEmailSvc
        API --> PdfGen
        Web --> PdfGen
    end
    
    subgraph "Email Operations"
        SendSingle[SendEmailAsync<br/>Single Recipient]
        SendHTML[SendEmailAsync<br/>HTML Content]
        SendBulk[SendBulkEmailAsync<br/>Multiple Recipients]
        
        AcsEmailSvc --> SendSingle
        AcsEmailSvc --> SendHTML
        AcsEmailSvc --> SendBulk
    end
    
    subgraph "External Delivery"
        SMTP[Email Delivery<br/>via ACS]
        ACS --> SMTP
    end
    
    style AcsEmailSvc fill:#e1ffe1
    style PdfGen fill:#ffe1e1
    style ACS fill:#f5e1ff
```

## Email Service Flow

```mermaid
sequenceDiagram
    participant App as Application
    participant Email as AcsEmailService
    participant Client as EmailClient SDK
    participant ACS as Azure Comm Services
    participant SMTP as Email Server
    
    App->>Email: SendEmailAsync(to, subject, body)
    Email->>Email: Validate EmailOptions
    Email->>Client: Create EmailMessage
    Client->>ACS: Send via API
    ACS->>SMTP: Deliver email
    SMTP-->>ACS: Delivery status
    ACS-->>Client: Response
    Client-->>Email: Send result
    Email->>Email: Log operation
    Email-->>App: Return success/failure
    
    Note over Email,ACS: Retry logic for failures
    Note over ACS,SMTP: External email delivery
```

### AcsEmailService.cs
Email service implementation using Azure Communication Services (ACS).

**Interface**: `IEmailService`

**Features**:
- Send single emails
- Send HTML emails
- Send bulk emails
- Azure Communication Services integration

**Constructor**:
```csharp
public class AcsEmailService : IEmailService
{
    private readonly ILogger _logger;
    private readonly EmailOptions _emailOptions;
    
    public AcsEmailService(
        ILogger<AcsEmailService> logger,
        IOptions<EmailOptions> emailOptions)
    {
        _logger = logger;
        _emailOptions = emailOptions.Value;
    }
}
```

**Methods**:

#### SendEmailAsync
```csharp
public async Task SendEmailAsync(string to, string subject, string body)
{
    await SendEmailAsync(to, subject, body, isHtml: false);
}
```

#### SendEmailAsync (HTML)
```csharp
public async Task SendEmailAsync(
    string to, 
    string subject, 
    string body, 
    bool isHtml)
{
    try
    {
        var emailClient = new EmailClient(_emailOptions.ConnectionString);
        
        var emailMessage = new EmailMessage(
            senderAddress: _emailOptions.FromEmail,
            recipientAddress: to,
            content: new EmailContent(subject)
            {
                PlainText = !isHtml ? body : null,
                Html = isHtml ? body : null
            });
        
        var operation = await emailClient.SendAsync(
            WaitUntil.Completed, 
            emailMessage);
        
        _logger.LogInformation(
            "Email sent to {Recipient}. Status: {Status}", 
            to, 
            operation.Value.Status);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to send email to {Recipient}", to);
        throw;
    }
}
```

#### SendBulkEmailAsync
```csharp
public async Task SendBulkEmailAsync(
    IEnumerable<string> recipients, 
    string subject, 
    string body)
{
    var tasks = recipients.Select(recipient => 
        SendEmailAsync(recipient, subject, body));
    
    await Task.WhenAll(tasks);
}
```

**Configuration**:
```json
{
  "EmailOptions": {
    "ConnectionString": "endpoint=https://your-acs.communication.azure.com/;accesskey=...",
    "FromEmail": "donotreply@yourdomain.com",
    "FromName": "MTOA Application"
  }
}
```

**Usage**:
```csharp
public class NotificationService
{
    private readonly IEmailService _emailService;
    
    public NotificationService(IEmailService emailService)
    {
        _emailService = emailService;
    }
    
    public async Task SendWelcomeEmailAsync(User user)
    {
        var subject = "Welcome to MTOA!";
        var body = $"<h1>Welcome {user.FullName}!</h1><p>Thank you for joining.</p>";
        
        await _emailService.SendEmailAsync(
            user.Email, 
            subject, 
            body, 
            isHtml: true);
    }
}
```

### PdfFileGeneration.cs
PDF file generation utility service.

**Purpose**: Generate PDF documents from data or HTML content.

**Methods**:

#### GeneratePdfFromHtml
```csharp
public static byte[] GeneratePdfFromHtml(string htmlContent)
{
    // Convert HTML to PDF
    // Returns PDF as byte array
}
```

#### GenerateReportPdf
```csharp
public static byte[] GenerateReportPdf(
    string title,
    IEnumerable<object> data)
{
    // Generate PDF report from structured data
    // Returns PDF as byte array
}
```

**Usage**:
```csharp
// Generate PDF from HTML
var html = "<html><body><h1>My Report</h1></body></html>";
var pdfBytes = PdfFileGeneration.GeneratePdfFromHtml(html);

// Save to file
await File.WriteAllBytesAsync("report.pdf", pdfBytes);

// Or return as HTTP response
return File(pdfBytes, "application/pdf", "report.pdf");
```

**Example: Export Links to PDF**:
```csharp
public async Task<byte[]> ExportGroupToPdfAsync(int groupId)
{
    var group = await _groupRepository.GetGroupWithLinksAsync(groupId);
    
    var html = $@"
        <html>
        <head>
            <style>
                body {{ font-family: Arial, sans-serif; }}
                h1 {{ color: #333; }}
                .link {{ margin: 10px 0; }}
            </style>
        </head>
        <body>
            <h1>{group.Name}</h1>
            <p>{group.Description}</p>
            <div>
                {string.Join("", group.Links.Select(link => 
                    $"<div class='link'><strong>{link.Name}</strong><br/>{link.SourceLink}</div>"))}
            </div>
        </body>
        </html>";
    
    return PdfFileGeneration.GeneratePdfFromHtml(html);
}
```

## Dependencies

### NuGet Packages
- **Azure.Communication.Email**: Azure Communication Services for email
- **iTextSharp** or **PdfSharp**: PDF generation libraries (implementation-dependent)
- **Microsoft.Extensions.Logging**: Logging abstractions
- **Microsoft.Extensions.Options**: Options pattern

### Internal Dependencies
- **MTOA.Interfaces**: Service interfaces
- **MTOA.Shared**: Configuration options

## Registration

### Dependency Injection
```csharp
// In Program.cs or Startup
builder.Services.AddScoped<IEmailService, AcsEmailService>();
builder.Services.AddSingleton<PdfFileGeneration>();

// Configure email options
builder.Services.AddOptions<EmailOptions>()
    .Bind(builder.Configuration.GetSection(EmailOptions.SectionName))
    .ValidateDataAnnotations();
```

### Via ServiceDefaults
Automatically registered when using `AddDataServicesDefault()`:
```csharp
builder.AddDataServicesDefault();  // Includes AcsEmailService
```

## Azure Communication Services Setup

### Prerequisites
1. Create Azure Communication Services resource
2. Configure email domain
3. Verify sender addresses
4. Get connection string

### Azure Portal Steps
```bash
# Create ACS resource
az communication create \
  --name "mtoa-communication" \
  --resource-group "your-rg" \
  --data-location "UnitedStates"

# Get connection string
az communication list-key \
  --name "mtoa-communication" \
  --resource-group "your-rg"
```

### Email Domain Configuration
1. Add email domain in Azure Portal
2. Verify domain ownership (DNS records)
3. Configure SPF and DKIM
4. Add sender addresses

## Error Handling

### Email Service Errors
```csharp
try
{
    await _emailService.SendEmailAsync(to, subject, body);
}
catch (RequestFailedException ex) when (ex.Status == 429)
{
    // Rate limit exceeded
    _logger.LogWarning("Email rate limit exceeded. Retrying...");
    await Task.Delay(TimeSpan.FromSeconds(60));
    await _emailService.SendEmailAsync(to, subject, body);
}
catch (RequestFailedException ex)
{
    // Other ACS errors
    _logger.LogError(ex, "Failed to send email via ACS");
    throw new EmailServiceException("Email delivery failed", ex);
}
```

### PDF Generation Errors
```csharp
try
{
    var pdf = PdfFileGeneration.GeneratePdfFromHtml(html);
    return pdf;
}
catch (Exception ex)
{
    _logger.LogError(ex, "Failed to generate PDF");
    throw new PdfGenerationException("PDF generation failed", ex);
}
```

## Best Practices

### Email Templates
Use templating engine for emails:
```csharp
public class EmailTemplateService
{
    public string RenderWelcomeEmail(User user)
    {
        return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <style>
                    body {{ font-family: Arial; }}
                    .header {{ background: #007bff; color: white; padding: 20px; }}
                </style>
            </head>
            <body>
                <div class='header'>
                    <h1>Welcome to MTOA!</h1>
                </div>
                <p>Hello {user.FullName},</p>
                <p>Thank you for joining our platform.</p>
            </body>
            </html>";
    }
}
```

### Async Email Sending
Use background jobs for bulk emails:
```csharp
public class BulkEmailJob
{
    private readonly IEmailService _emailService;
    private readonly IBackgroundJobClient _jobClient;
    
    public void QueueBulkEmail(List<string> recipients, string subject, string body)
    {
        _jobClient.Enqueue(() => 
            _emailService.SendBulkEmailAsync(recipients, subject, body));
    }
}
```

### PDF Optimization
Optimize PDF generation:
```csharp
public static class PdfFileGeneration
{
    // Cache compiled templates
    private static readonly Dictionary<string, CompiledTemplate> _templateCache = new();
    
    public static byte[] GeneratePdfFromTemplate(
        string templateName, 
        object data)
    {
        if (!_templateCache.TryGetValue(templateName, out var template))
        {
            template = CompileTemplate(templateName);
            _templateCache[templateName] = template;
        }
        
        var html = template.Render(data);
        return GeneratePdfFromHtml(html);
    }
}
```

## Testing

### Mock Email Service
```csharp
public class MockEmailService : IEmailService
{
    public List<SentEmail> SentEmails { get; } = new();
    
    public Task SendEmailAsync(string to, string subject, string body)
    {
        SentEmails.Add(new SentEmail(to, subject, body));
        return Task.CompletedTask;
    }
    
    public Task SendBulkEmailAsync(IEnumerable<string> recipients, string subject, string body)
    {
        foreach (var recipient in recipients)
        {
            SentEmails.Add(new SentEmail(recipient, subject, body));
        }
        return Task.CompletedTask;
    }
}

// In tests
var emailService = new MockEmailService();
await myService.SendNotificationAsync(user);
Assert.Single(emailService.SentEmails);
Assert.Equal(user.Email, emailService.SentEmails[0].To);
```

### Test PDF Generation
```csharp
[Fact]
public void GeneratePdfFromHtml_ValidHtml_ReturnsPdf()
{
    // Arrange
    var html = "<html><body>Test</body></html>";
    
    // Act
    var pdf = PdfFileGeneration.GeneratePdfFromHtml(html);
    
    // Assert
    Assert.NotNull(pdf);
    Assert.NotEmpty(pdf);
    Assert.Equal(0x25, pdf[0]); // PDF magic number '%'
}
```

## Performance Considerations

### Email Throttling
Implement rate limiting:
```csharp
public class ThrottledEmailService : IEmailService
{
    private readonly IEmailService _inner;
    private readonly SemaphoreSlim _semaphore;
    
    public ThrottledEmailService(IEmailService inner, int maxConcurrent = 10)
    {
        _inner = inner;
        _semaphore = new SemaphoreSlim(maxConcurrent);
    }
    
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        await _semaphore.WaitAsync();
        try
        {
            await _inner.SendEmailAsync(to, subject, body);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
```

### PDF Caching
Cache generated PDFs:
```csharp
public class CachedPdfService
{
    private readonly IMemoryCache _cache;
    
    public byte[] GetOrGeneratePdf(string key, Func<byte[]> generator)
    {
        return _cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
            return generator();
        });
    }
}
```

## Related Documentation
- [Azure Communication Services Documentation](https://learn.microsoft.com/azure/communication-services/)
- [Interfaces Project](../MTOA.Interfaces/README.md)
- [Shared Project](../MTOA.Shared/README.md)

## Microsoft Documentation Resources

### Azure Communication Services
- [Azure Communication Services overview](https://learn.microsoft.com/azure/communication-services/overview)
- [Email service in Azure Communication Services](https://learn.microsoft.com/azure/communication-services/concepts/email/email-overview)
- [Quickstart: Send an email](https://learn.microsoft.com/azure/communication-services/quickstarts/email/send-email)
- [Email client library for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/communication.email-readme)

### PDF Generation
- [iTextSharp documentation](https://github.com/itext/itextsharp)
- [QuestPDF documentation](https://www.questpdf.com/)
- [DinkToPdf](https://github.com/rdvojmoc/DinkToPdf)

### File I/O
- [File and stream I/O](https://learn.microsoft.com/dotnet/standard/io/)
- [File system and the registry](https://learn.microsoft.com/dotnet/csharp/programming-guide/file-system/)

### Email Best Practices
- [Email best practices](https://learn.microsoft.com/azure/communication-services/concepts/email/email-best-practices)
- [Email sending guidelines](https://learn.microsoft.com/azure/communication-services/concepts/email/email-guidelines)

### Security
- [Azure Communication Services security](https://learn.microsoft.com/azure/communication-services/concepts/security)
- [Authentication and authorization](https://learn.microsoft.com/azure/communication-services/concepts/authentication)

### GitHub Resources
- [Azure Communication Services samples](https://github.com/Azure-Samples/communication-services-dotnet-quickstarts)
