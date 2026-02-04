using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using MTOA.Interfaces.General;
using MTOA.Interfaces.Generation;
using MTOA.Interfaces.Read;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

namespace MTOA.Data.AI;

public class DataRecommendationService(
    ILogger logger,
    ITenantContext tenantContext,
    ITenantReadRepository tenantReadRepository,
    IChatClient client)
    : IRecommendationService
{
    public async Task<IReadOnlyList<string>> GetRecommendationsAsync(string prompt, int maxResults = 20)
    {
        logger.LogInformation("Getting category recommendations for prompt: {Input}", prompt);

        var tenantId = tenantContext.TenantId;
        logger.LogInformation("Using tenant ID: {TenantId}", tenantId);

        try
        {
            var tenant = await tenantReadRepository.GetAsync(tenantId);
            if (!tenant.HasBeenFound)
            {
                logger.LogWarning("Tenant with ID {TenantId} not found.", tenantId);
                return [];
            }
            
            // You can use tenant-specific data if needed
            var tenantDescription = tenant.Data!.Description;
            logger.LogInformation("Tenant description: {Description}", tenantDescription);
            
            var requestOptions = new ChatOptions
            {
                Temperature = 1.0f,
                TopP = 1.0f,
                FrequencyPenalty = 0.0f,
                PresencePenalty = 0.0f
            };
            var systemPrompt = "You are recommendation engine, focusing on technical terms in Microsoft company wide products." + 
                               "Company that you are working for has following description: " + tenantDescription + 
                               ". Use this information to provide better recommendations.";
            IEnumerable<ChatMessage> messages =
            [
                new(ChatRole.System, systemPrompt),
                new(ChatRole.User,
                    prompt +
                    ". Return the results as an array of strings (as plain text), separated by ;, with a maximum of " +
                    maxResults + " results.")
            ];

            var response = await client.GetResponseAsync(messages, requestOptions);
            var received = response.Text;
            if (string.IsNullOrEmpty(received))
            {
                logger.LogInformation("No recommendations received.");
                return [];
            }

            var recommendations =
                received.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            logger.LogInformation("Received {Count} recommendations.", recommendations.Length);
            return recommendations;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error getting category recommendations.");
            return [];
        }
    }
}