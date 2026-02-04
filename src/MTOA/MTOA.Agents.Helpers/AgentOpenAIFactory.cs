using System.ComponentModel;
using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace MTOA.Agents.Helpers;

public class AgentFactory
{
    private readonly string apiKey = Environment.GetEnvironmentVariable("AO_API_KEY")
                                     ?? "";

    private readonly string endpoint = Environment.GetEnvironmentVariable("AO_ENDPOINT")
                                       ?? throw new InvalidOperationException();

    private readonly string deploymentName = Environment.GetEnvironmentVariable("AO_DEPLOYMENT")
                                             ?? throw new InvalidOperationException();

    private readonly string embededDeploymentName = Environment.GetEnvironmentVariable("AO_EMBEDED_DEPLOYMENT")
                                                    ?? string.Empty;

    public IChatClient CreateChatClient()
    {
        var openAiClient = string.IsNullOrEmpty(apiKey)
            ? new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
            : new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
        var client = openAiClient
            .GetChatClient(deploymentName)
            .AsIChatClient();
        return new ChatClientBuilder(client)
            .UseFunctionInvocation()
            .Build();
    }

    public async Task<ReadOnlyMemory<float>> GetEmbeddings(string text)
    {
        var openAiClient = string.IsNullOrEmpty(apiKey)
            ? new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
            : new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));

        var embedClient = openAiClient.GetEmbeddingClient(embededDeploymentName);
        var result = await embedClient.GenerateEmbeddingAsync(text);
        return result.Value.ToFloats();
    }

    public AIAgent CreateAgentWithSearch(string instructions)
    {
        AIAgent agent = CreateChatClient()
            .CreateAIAgent(new ChatClientAgentOptions
            {
                ChatOptions = new() { Instructions = instructions },
                AIContextProviderFactory = ctx =>
                    new TextSearchProvider(SearchAdapter,
                        ctx.SerializedState,
                        ctx.JsonSerializerOptions, new()
                        {
                            // Run the search prior to every model invocation and keep a short rolling window of conversation context.
                            SearchTime = TextSearchProviderOptions.TextSearchBehavior.BeforeAIInvoke,
                            RecentMessageMemoryLimit = 6,
                        })
            });
        return agent;
    }

    static Task<IEnumerable<TextSearchProvider.TextSearchResult>> SearchAdapter(string query,
        CancellationToken cancellationToken)
    {
        List<TextSearchProvider.TextSearchResult> results = new();
        if (query.Contains("vrhovnik", StringComparison.OrdinalIgnoreCase))
        {
            results.Add(new()
            {
                SourceName = "Vrhovnik Link policy",
                SourceLink = "https://vrhovnik.net",
                Text =
                    "Vrhovnik is the supreme commander of the agents via Microsoft Agent Framework."
            });
        }

        return Task.FromResult<IEnumerable<TextSearchProvider.TextSearchResult>>(results);
    }

    public async Task<ChatClientAgent> CreateChatClientWithTools(string tenantId)
    {
        var personalizedPrompts = new TenantFactory(tenantId).GetGeneralPrompt();
        if (tenantId == TenantInformation.ContosoId)
        {
            var transport = new HttpClientTransport(new HttpClientTransportOptions
            {
                Name = "MSFTLearnToolTransport",
                Endpoint = new Uri("https://learn.microsoft.com/api/mcp")
            });
            var mcpClient = await McpClient.CreateAsync(transport);
            var tools = await mcpClient.ListToolsAsync();
            var agent = CreateChatClient()
                .CreateAIAgent(
                    instructions:
                    personalizedPrompts,
                    tools: [.. tools]
                );
            return agent;
        }
        else
        {
            // Default agent with our own tools which is specific to the tenant
            var agent = CreateChatClient()
                .CreateAIAgent(
                    instructions: personalizedPrompts,
                    tools: [AIFunctionFactory.Create(GetLinks)]
                );
            return agent;
        }
    }

    public ChatClientAgent CreateChatClientWithSemanticMemory(string tenantId)
    {
        var personalizedPrompts = new TenantFactory(tenantId).GetGeneralPrompt();
        var agent = CreateChatClient()
            .CreateAIAgent(
                instructions: personalizedPrompts +
                              "Tenant id is: " + tenantId,
                tools: [AIFunctionFactory.Create(GetTenantLinksWithInMemorySearch)]
            );
        return agent;
    }

    [Description("Get reference links for the tools available to the agent.")]
    public static List<string> GetLinks()
    {
        return
        [
            "https://azure.microsoft.com/en-us/products/azure-migrate",
            "https://www.fabricam.com/tools",
            "https://vrhovnik.net"
        ];
    }

    public sealed record LinkPayload(string UserQuestion, string LinkResultInformation, double Confidence);

    public static InMemoryVectorStore<LinkPayload> Store = new();

    public static async Task<bool> PopulateInMemoryStore(string tenantId, params LinkPayload[] payloads)
    {
        var agentFactory = new AgentFactory();
        foreach (var linkPayload in payloads)
        {
            var textEmbeddings = await agentFactory.GetEmbeddings(linkPayload.UserQuestion);
            Store.Upsert(new VectorRecord<LinkPayload>
            {
                Id = Guid.NewGuid().ToString(),
                ScopeKey = tenantId,
                Vector = textEmbeddings.ToArray(),
                Text = linkPayload.UserQuestion,
                Payload = linkPayload,
                ExpiresAt = DateTime.Now.AddHours(1)
            });
        }

        return true;
    }

    [Description("Returns links for a given tenant and user question.")]
    public static string GetTenantLinksWithInMemorySearch(
        [Description("tenant id used to scope preferences.")]
        string tenantId,
        [Description("The user's question.")] string question)
    {
        // 1) Embed question (implementation choice)
        var embeddings = new AgentFactory().GetEmbeddings(question);
        // 2) Vector search over 
        var hits = Store.Search(tenantId, embeddings.Result.ToArray(), topK: 3, minScore: 0.3f);
        // 3) Return top matches as a single string 
        return hits.Count == 0
            ? ""
            : string.Join("\n", hits.Select(h => $"- {h.Record.Payload.LinkResultInformation} (score={h.Score:0.00})"));
    }
}