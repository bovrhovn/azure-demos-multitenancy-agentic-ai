# MTOA.Data.AI

Azure OpenAI integration service providing AI-powered recommendations and link generation using GPT models.

## Overview

MTOA.Data.AI integrates Azure OpenAI services into the MTOA application, providing intelligent recommendations and AI-powered link generation capabilities. It uses GPT models to generate contextual suggestions based on user data and requirements.

## Purpose

This project provides:
- AI-powered data recommendations
- Link generation using GPT models
- Azure OpenAI service integration
- Structured JSON response handling
- Custom model converters for OpenAI responses

## Key Components

### DataRecommendationService.cs
Provides AI-powered recommendations for user data:
- Generates suggestions based on user context
- Uses Azure OpenAI Chat Completions API
- Returns structured recommendation data
- Handles API errors and retries

### LinkGenerationService.cs
Generates links and content using AI:
- Creates link suggestions with metadata
- Generates descriptions and titles
- Processes natural language requests
- Produces LinkGenerationModel results

### LinkGenerationModelConverter.cs
Custom JSON converter for OpenAI responses:
- Parses streaming responses
- Handles JSON format variations
- Converts to strongly-typed models
- Error handling for malformed responses

## Project Structure

```
MTOA.Data.AI/
├── MTOA.Data.AI.csproj
├── DataRecommendationService.cs      # AI recommendations
├── LinkGenerationService.cs          # Link generation
└── LinkGenerationModelConverter.cs   # Response parsing
```

## AI Integration Architecture

```mermaid
graph TB
    subgraph "API Layer"
        LinkGenAPI[MTOA.LinkGenerator.Api<br/>Controllers/Endpoints]
    end
    
    subgraph "Service Interfaces"
        IRecommendSvc[IRecommendationService]
        ILinkGenSvc[ILinkGenerationService]
        
        LinkGenAPI --> IRecommendSvc
        LinkGenAPI --> ILinkGenSvc
    end
    
    subgraph "MTOA.Data.AI Implementation"
        DataRecommendSvc[DataRecommendationService]
        LinkGenSvc[LinkGenerationService]
        Converter[LinkGenerationModelConverter<br/>JSON Parser]
        
        IRecommendSvc -.implements.-> DataRecommendSvc
        ILinkGenSvc -.implements.-> LinkGenSvc
        
        LinkGenSvc --> Converter
        DataRecommendSvc --> Converter
    end
    
    subgraph "Azure OpenAI SDK"
        OpenAIClient[AzureOpenAIClient]
        ChatClient[ChatClient]
        
        DataRecommendSvc --> OpenAIClient
        LinkGenSvc --> OpenAIClient
        OpenAIClient --> ChatClient
    end
    
    subgraph "Configuration"
        AIOptions[AIOptions<br/>Endpoint, ApiKey<br/>DeploymentName]
        
        DataRecommendSvc --> AIOptions
        LinkGenSvc --> AIOptions
    end
    
    subgraph "Azure OpenAI Service"
        GPT4[GPT-4 Model]
        GPT35[GPT-3.5 Turbo]
        
        ChatClient --> GPT4
        ChatClient --> GPT35
    end
    
    subgraph "Response Flow"
        Prompt[User Prompt<br/>Context]
        Response[Structured JSON<br/>Response]
        Model[LinkGenerationModel<br/>Parsed Result]
        
        Prompt --> ChatClient
        ChatClient --> Response
        Response --> Converter
        Converter --> Model
    end
    
    style DataRecommendSvc fill:#bfb
    style LinkGenSvc fill:#bfb
    style Converter fill:#fbf
    style GPT4 fill:#f5e1ff
    style GPT35 fill:#f5e1ff
```

## AI Request Flow

```mermaid
sequenceDiagram
    participant API as API Endpoint
    participant Svc as LinkGenerationService
    participant Client as AzureOpenAIClient
    participant OpenAI as Azure OpenAI
    participant Conv as JSON Converter
    
    API->>Svc: GenerateLinksAsync(topic, count)
    Svc->>Svc: Construct prompt with context
    Svc->>Client: CompleteChatAsync(messages, options)
    Client->>OpenAI: HTTP Request with prompt
    OpenAI->>OpenAI: Process with GPT model
    OpenAI->>Client: JSON response
    Client->>Svc: ChatCompletion result
    Svc->>Conv: Deserialize JSON to model
    Conv->>Conv: Parse and validate structure
    Conv->>Svc: LinkGenerationModel
    Svc->>API: Return generated links
    
    Note over Svc,OpenAI: Rate limiting and retry logic
    Note over Conv: Handles malformed responses
```

## Dependencies

### Internal Projects
- **MTOA.Interfaces**: Service interfaces (`IRecommendationService`, `ILinkGenerationService`)
- **MTOA.Entities**: Domain models (`LinkGenerationModel`, etc.)

### NuGet Packages
- **Azure.AI.OpenAI**: Azure OpenAI SDK
- **Microsoft.Extensions.Logging**: Logging abstractions
- **System.Text.Json**: JSON serialization

## Configuration

### AIOptions
Configure in `appsettings.json`:
```json
{
  "AIOptions": {
    "Endpoint": "https://your-openai.openai.azure.com/",
    "ApiKey": "your-api-key",
    "DeploymentName": "gpt-4"
  }
}
```

### Supported Models
- GPT-4
- GPT-4 Turbo
- GPT-3.5 Turbo
- Any Azure OpenAI deployment

### Registration in DI Container
```csharp
// In Program.cs
builder.Services.AddOptions<AIOptions>()
    .Bind(builder.Configuration.GetSection(AIOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

var aiOptions = builder.Configuration.GetSection(AIOptions.SectionName).Get<AIOptions>();

builder.Services.AddScoped<IRecommendationService, DataRecommendationService>(_ =>
    new DataRecommendationService(
        loggerFactory.CreateLogger("backend"),
        aiOptions.Endpoint,
        aiOptions.DeploymentName,
        aiOptions.ApiKey
    )
);

builder.Services.AddScoped<ILinkGenerationService, LinkGenerationService>(_ =>
    new LinkGenerationService(
        loggerFactory.CreateLogger("backend"),
        aiOptions.Endpoint,
        aiOptions.DeploymentName,
        aiOptions.ApiKey
    )
);
```

## Usage

### DataRecommendationService

#### Get Recommendations
```csharp
var recommendationService = serviceProvider.GetRequiredService<IRecommendationService>();

// Get recommendations based on user context
var recommendations = await recommendationService.GetRecommendationsAsync(
    userId: 123,
    context: "User is interested in technology and programming"
);

// Process recommendations
foreach (var recommendation in recommendations)
{
    Console.WriteLine($"Suggestion: {recommendation.Title}");
    Console.WriteLine($"Description: {recommendation.Description}");
}
```

#### Implementation Details
- Constructs prompts with user context
- Sends requests to Azure OpenAI
- Parses JSON responses
- Returns structured recommendation objects
- Handles rate limiting and errors

### LinkGenerationService

#### Generate Links
```csharp
var linkGenService = serviceProvider.GetRequiredService<ILinkGenerationService>();

// Generate links based on topic
var links = await linkGenService.GenerateLinksAsync(
    topic: "Machine learning tutorials",
    count: 5
);

// Use generated links
foreach (var link in links)
{
    Console.WriteLine($"Title: {link.Title}");
    Console.WriteLine($"URL: {link.Url}");
    Console.WriteLine($"Description: {link.Description}");
}
```

#### Features
- Natural language processing
- Context-aware generation
- Metadata extraction
- Quality filtering
- Relevance ranking

## Azure OpenAI Integration

### Chat Completions API
Both services use the Chat Completions API:

```csharp
var chatClient = new AzureOpenAIClient(
    new Uri(endpoint),
    new AzureKeyCredential(apiKey)
).GetChatClient(deploymentName);

var completion = await chatClient.CompleteChatAsync(
    messages: chatMessages,
    options: new ChatCompletionOptions
    {
        Temperature = 0.7f,
        MaxTokens = 1000,
        ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
    }
);
```

### Prompt Engineering
Services use carefully crafted prompts:

**System Prompt Example**:
```
You are a helpful assistant that generates relevant link recommendations.
Format your response as JSON with the following structure:
{
  "links": [
    {
      "title": "Link title",
      "url": "https://example.com",
      "description": "Brief description"
    }
  ]
}
```

**User Prompt Example**:
```
Generate 5 high-quality links about: {topic}
Focus on: {criteria}
Target audience: {audience}
```

### Response Handling

#### JSON Parsing
```csharp
var responseContent = completion.Content[0].Text;
var result = JsonSerializer.Deserialize<LinkGenerationModel>(
    responseContent,
    new JsonSerializerOptions
    {
        Converters = { new LinkGenerationModelConverter() },
        PropertyNameCaseInsensitive = true
    }
);
```

#### Error Handling
```csharp
try
{
    var result = await GenerateAsync(prompt);
    return result;
}
catch (RequestFailedException ex) when (ex.Status == 429)
{
    // Rate limit exceeded - retry with backoff
    await Task.Delay(TimeSpan.FromSeconds(5));
    return await GenerateAsync(prompt);
}
catch (RequestFailedException ex)
{
    _logger.LogError(ex, "Azure OpenAI request failed");
    throw new AIServiceException("Failed to generate recommendations", ex);
}
```

## LinkGenerationModelConverter

### Purpose
Handles various JSON response formats from OpenAI:
- Streaming responses
- Nested JSON structures
- Missing fields
- Type conversions

### Implementation
```csharp
public class LinkGenerationModelConverter : JsonConverter<LinkGenerationModel>
{
    public override LinkGenerationModel Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        // Parse JSON structure
        // Handle variations in response format
        // Return strongly-typed model
    }

    public override void Write(
        Utf8JsonWriter writer,
        LinkGenerationModel value,
        JsonSerializerOptions options)
    {
        // Serialize model to JSON
    }
}
```

## Performance Considerations

### Caching
Consider caching AI responses:
```csharp
public class CachedRecommendationService : IRecommendationService
{
    private readonly IRecommendationService _inner;
    private readonly IMemoryCache _cache;

    public async Task<IEnumerable<Recommendation>> GetRecommendationsAsync(
        int userId,
        string context)
    {
        var cacheKey = $"recommendations:{userId}:{context.GetHashCode()}";
        
        if (_cache.TryGetValue(cacheKey, out IEnumerable<Recommendation> cached))
        {
            return cached;
        }

        var result = await _inner.GetRecommendationsAsync(userId, context);
        
        _cache.Set(cacheKey, result, TimeSpan.FromHours(1));
        
        return result;
    }
}
```

### Rate Limiting
Azure OpenAI has rate limits:
- Implement exponential backoff
- Queue requests during high load
- Monitor usage metrics
- Consider token limits per request

### Token Management
```csharp
// Estimate tokens before request
var estimatedTokens = EstimateTokenCount(prompt);

if (estimatedTokens > maxTokens)
{
    // Truncate or split prompt
    prompt = TruncateToTokenLimit(prompt, maxTokens);
}
```

## Cost Optimization

### Best Practices
1. **Prompt Efficiency**: Keep prompts concise
2. **Response Size**: Request only needed data
3. **Caching**: Cache frequently requested results
4. **Batch Operations**: Combine multiple requests when possible
5. **Model Selection**: Use GPT-3.5 for simpler tasks

### Monitoring Costs
```csharp
// Log token usage
_logger.LogInformation(
    "AI request completed. Prompt tokens: {PromptTokens}, Completion tokens: {CompletionTokens}",
    completion.Usage.PromptTokens,
    completion.Usage.CompletionTokens
);
```

## Testing

### Unit Testing
Mock the AI services:
```csharp
var mockRecommendationService = new Mock<IRecommendationService>();
mockRecommendationService
    .Setup(s => s.GetRecommendationsAsync(It.IsAny<int>(), It.IsAny<string>()))
    .ReturnsAsync(new[] {
        new Recommendation { Title = "Test", Description = "Mock data" }
    });
```

### Integration Testing
Use a test deployment:
```json
{
  "AIOptions": {
    "Endpoint": "https://test-openai.openai.azure.com/",
    "DeploymentName": "gpt-3.5-turbo-test",
    "ApiKey": "test-api-key"
  }
}
```

## Security

### API Key Protection
- Store in Azure Key Vault
- Use Managed Identity when possible
- Never commit keys to source control
- Rotate keys regularly

### Content Filtering
Azure OpenAI includes content filtering:
- Hate speech detection
- Violence detection
- Sexual content detection
- Self-harm detection

### Data Privacy
- No training on your data by default
- Prompts and completions are private
- Follow data residency requirements
- Review Azure OpenAI terms of service

## Error Handling

### Common Errors
- **401 Unauthorized**: Invalid API key
- **429 Rate Limit**: Too many requests
- **400 Bad Request**: Invalid prompt or parameters
- **500 Server Error**: Azure service issues

### Retry Strategy
```csharp
var retryPolicy = Policy
    .Handle<RequestFailedException>(ex => ex.Status == 429)
    .WaitAndRetryAsync(
        retryCount: 3,
        sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))
    );

await retryPolicy.ExecuteAsync(async () =>
{
    return await GenerateRecommendationsAsync(context);
});
```

## Monitoring

### Logging
```csharp
_logger.LogInformation("Requesting recommendations for user {UserId}", userId);
_logger.LogDebug("Prompt: {Prompt}", prompt);
_logger.LogInformation("Received {Count} recommendations", results.Count());
```

### Metrics
Track:
- Request count
- Token usage
- Response times
- Error rates
- Cache hit rates

## Related Documentation
- [Azure OpenAI Documentation](https://learn.microsoft.com/azure/ai-services/openai/)
- [Interfaces Project](../MTOA.Interfaces/README.md)
- [Entities Project](../MTOA.Entities/README.md)
- [LinkGenerator API](../MTOA.LinkGenerator.Api/README.md)

## Microsoft Documentation Resources

### Azure OpenAI Service
- [Azure OpenAI Service overview](https://learn.microsoft.com/azure/ai-services/openai/overview)
- [Quickstart: Get started with Azure OpenAI Service](https://learn.microsoft.com/azure/ai-services/openai/chatgpt-quickstart)
- [Azure OpenAI Service models](https://learn.microsoft.com/azure/ai-services/openai/concepts/models)
- [GPT-4 and GPT-4 Turbo](https://learn.microsoft.com/azure/ai-services/openai/concepts/models#gpt-4-and-gpt-4-turbo-models)
- [GPT-3.5 Turbo](https://learn.microsoft.com/azure/ai-services/openai/concepts/models#gpt-35-models)

### Azure.AI.OpenAI SDK
- [Azure.AI.OpenAI client library for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/ai.openai-readme)
- [How to work with the ChatGPT and GPT-4 models](https://learn.microsoft.com/azure/ai-services/openai/how-to/chatgpt)
- [Azure OpenAI Service REST API reference](https://learn.microsoft.com/azure/ai-services/openai/reference)

### Prompt Engineering
- [Introduction to prompt engineering](https://learn.microsoft.com/azure/ai-services/openai/concepts/prompt-engineering)
- [System message framework and template recommendations](https://learn.microsoft.com/azure/ai-services/openai/concepts/system-message)
- [Prompt engineering techniques](https://learn.microsoft.com/azure/ai-services/openai/concepts/advanced-prompt-engineering)

### Security and Best Practices
- [Azure OpenAI Service data, privacy, and security](https://learn.microsoft.com/legal/cognitive-services/openai/data-privacy)
- [Manage Azure OpenAI Service quotas](https://learn.microsoft.com/azure/ai-services/openai/how-to/quota)
- [Azure OpenAI Service abuse monitoring](https://learn.microsoft.com/azure/ai-services/openai/concepts/abuse-monitoring)

### Cost Management
- [Azure OpenAI Service pricing](https://azure.microsoft.com/pricing/details/cognitive-services/openai-service/)
- [Plan and manage costs for Azure AI services](https://learn.microsoft.com/azure/ai-services/plan-manage-costs)

### GitHub Resources
- [Azure OpenAI Samples](https://github.com/Azure-Samples/openai)
- [Azure OpenAI .NET Samples](https://github.com/Azure-Samples/openai-dotnet-samples)
