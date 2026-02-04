using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using MTOA.Interfaces.Generation;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

namespace MTOA.Data.AI;

public class DataRecommendationService(ILogger logger, IChatClient client)
    : IRecommendationService
{
    public async Task<IReadOnlyList<string>> GetRecommendationsAsync(string prompt, int maxResults = 20)
    {
        logger.LogInformation("Getting category recommendations for prompt: {Input}", prompt);
        try
        {
            var requestOptions = new ChatOptions
            {
                Temperature = 1.0f,
                TopP = 1.0f,
                FrequencyPenalty = 0.0f,
                PresencePenalty = 0.0f
            };
            IEnumerable<ChatMessage> messages =
            [
                new(ChatRole.System,
                    "You are recommendation engine, focusing on technical terms in Microsoft company wide products."),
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