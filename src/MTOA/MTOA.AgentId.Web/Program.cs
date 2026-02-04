using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Abstractions;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.TokenCacheProviders.InMemory;
using MTOA.AgentId.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOptions<AzureAdOptions>()
    .Bind(builder.Configuration.GetSection(AzureAdOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddOptions<AzureOpenAIOptions>()
    .Bind(builder.Configuration.GetSection(AzureOpenAIOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddMicrosoftIdentityWebApiAuthentication(builder.Configuration)
    .EnableTokenAcquisitionToCallDownstreamApi()
    .AddDownstreamApi(
        "agent-identity",
        builder.Configuration.GetSection("DownstreamApis:agent-identity")
    );
builder.Services.AddAgentIdentities();
builder.Services.AddInMemoryTokenCaches();
builder.Services.AddMicrosoftIdentityAzureTokenCredential();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok("Healthy"));
app.MapGet("/call-agent-with-identity/{id}", async (HttpContext httpContext, string id,
    MicrosoftIdentityTokenCredential credential,
    IDownstreamApi downstreamApi,
    IOptions<AzureOpenAIOptions> azureAIOptions) =>
{
     credential.Options.WithAgentIdentity(id);
     credential.Options.RequestAppToken = true;
     var openAiClient = new AzureOpenAIClient(new Uri(azureAIOptions.Value.Endpoint),
         credential);
     var client = openAiClient
         .GetChatClient(azureAIOptions.Value.DeploymentName)
         .AsIChatClient();
     var invoker = new ChatClientBuilder(client)
         .UseFunctionInvocation()
         .Build();
     var agent = invoker
         .CreateAIAgent(instructions: "You are helpful AI assistant. " +
                                      "You always say hi to the user with their " +
                                      "name which you get from signed in token.");
     var result = await agent.RunAsync("give me 5 links about agentic AI");
     return Results.Ok(result.Text);
});
// Create an Agent identity
app.MapGet("/create-identity",
    async (HttpContext httpContext, IOptions<AzureAdOptions> azureAdOptions) =>
    {
        try
        {
            var information = azureAdOptions.Value;
            // Get the service to call the downstream API (preconfigured in the appsettings.json file)
            var downstreamApi = httpContext.RequestServices.GetRequiredService<IDownstreamApi>();
            var agentName = "My agent identity";
            var userId = azureAdOptions.Value.SponsorId;
            var req = new CreateAgentIdentityRequest
            {
                DisplayName = agentName,
                AgentIdentityBlueprintId = information.ClientId,
                SponsorsOdataBind = [$"https://graph.microsoft.com/v1.0/users/{userId}"]
            };

            var jsonResult = await downstreamApi.PostForAppAsync<CreateAgentIdentityRequest, AgentIdentity>(
                "agent-identity",
                req);

            return jsonResult?.id;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    });

// Delete an Agent identity
app.MapDelete("/delete-agent-identity/{id}",
    async (HttpContext httpContext, string id) =>
    {
        var downstreamApi = httpContext.RequestServices.GetRequiredService<IDownstreamApi>();
        var jsonResult = await downstreamApi.DeleteForAppAsync<string, string>(
            "agent-identity",
            null!,
            options => { options.RelativePath += $"/{id}"; });
        return Results.Ok(jsonResult);
    });

app.Run();