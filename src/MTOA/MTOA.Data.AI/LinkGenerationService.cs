using System.Text.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Client;
using MTOA.Entities;
using MTOA.Interfaces.Generation;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

namespace MTOA.Data.AI;

public class LinkGenerationService(
    ILogger logger,
    IChatClient client) : ILinkGenerationService
{
    // private readonly AzureOpenAIClient client = string.IsNullOrEmpty(apiKey)
    //     ? new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
    //     : new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));

    public async Task<List<LinkGenerationModel>> GetLinksAsync(string category, List<string> topics)
    {
        logger.LogInformation("Generating links for category: {Category} with topics: {Topics}", category,
            string.Join(", ", topics));
        var list = new List<LinkGenerationModel>();
        var transport = new HttpClientTransport(new HttpClientTransportOptions
        {
            Name = "MSFTLearnToolTransport",
            Endpoint = new Uri("https://learn.microsoft.com/api/mcp")
        });

        try
        {
            var mcpClient = await McpClient.CreateAsync(transport);
            var tools = await mcpClient.ListToolsAsync();
            logger.LogInformation("Retrieved {Count} MCP tools.", tools.Count);
            var question = "Give me official recommendations about " + category + ". " +
                           "Keywords to based search on:  " + string.Join(",", topics) + ". " +
                           "Start with guides from start to end based on official documentation. " +
                           "Cite links. " +
                           "Use json format with title, description, link and when that link was published. " +
                           "If last updated data is provided, use that for published date." +
                           "Return raw json format. If there are no results or if there are any errors, return an empty list.";
            var agent = client
                .CreateAIAgent(
                    instructions:
                    "You answer questions about Microsoft products strictly " +
                    "using Microsoft Learn documentation. Prefer citing URLs returned by the tools.",
                    tools: [.. tools] // MCP tools become callable tools for the agent
                );
            var answer = await agent.RunAsync(
                question
            );
            var answerText = answer.Text;
            logger.LogInformation("Returning answer {AIResponse}", answerText);

            if (string.IsNullOrEmpty(answerText))
            {
                logger.LogWarning("No links were provided.");
                return list;
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            options.Converters.Add(new LinkGenerationModelConverter());
            var models =
                JsonSerializer.Deserialize<List<LinkGenerationModel>>(answerText, options);

            if (models == null || models.Count == 0)
            {
                logger.LogWarning("No links could be deserialized from the response.");
                return list;
            }

            list = models.ToList();
            logger.LogInformation("Generated {Count} links.", list?.Count ?? 0);
            return list ?? [];
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
        }

        return list;
    }

    public async Task<string> GenerateSummaryAsync(params IEnumerable<string> links)
    {
        logger.LogInformation("Generating summary for {Count} links.", links.Count());
        if (!links.Any())
        {
            logger.LogWarning("No links provided for summary generation.");
            return string.Empty;
        }

        try
        {
            var systemMsg = "You check the provided url and get short summary of that url. " +
                            "Prefer the provided URL(s); if missing or invalid, use web search to locate the best official source." +
                            "Extract only the main article body; ignore navigation, ads, and user comments." +
                            "You act as technical person, working as an architect and hard code developer. " +
                            "You are allowed to use technical jargon to describe in simple words, what the page contains. " +
                            "Keep the summary very short, maximum 4 sentences which should not go beyond 400 characters. " +
                            "If there is any unappropriate words, exclude them from the summary. " +
                            "You return just summary, plain text, without any data structure. " +
                            "If no summary is found or if page is gated or blocked, return empty string.";
            IEnumerable<ChatMessage> messages =
            [
                new(ChatRole.System, systemMsg),
                new(ChatRole.User,
                    $"Give me a short summary for the following links: {string.Join(", ", links)}")
            ];

            var response = await client.GetResponseAsync(messages);
            var received = response.Text;
            logger.LogInformation("Returning answer {AIResponse}", received);
            return received;
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
        }

        return string.Empty;
    }
}