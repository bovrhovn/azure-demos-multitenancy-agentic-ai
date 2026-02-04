using Azure.AI.Agents.Persistent;
using Azure.Identity;

namespace MTOA.Agents.Helpers;

public class AgentFoundryAIFactory
{
    private readonly string endpoint = Environment.GetEnvironmentVariable("FOUNDRY_ENDPOINT")
                                       ?? throw new InvalidOperationException();

    private readonly string deploymentName = Environment.GetEnvironmentVariable("FOUNDRY_DEPLOYMENT")
                                             ?? throw new InvalidOperationException();

    public async Task<string> AskAnAgent(string tenantId, string question)
    {
        var persistentAgentsClient = new PersistentAgentsClient(endpoint, new DefaultAzureCredential());

        var agentMetadata = await persistentAgentsClient.Administration.CreateAgentAsync(
            model: deploymentName,
            name: tenantId,
            instructions: TenantInformation.GetTenantInformation(tenantId)
        );

        var thread = await persistentAgentsClient.Threads.CreateThreadAsync();
        await persistentAgentsClient.Messages.CreateMessageAsync(
            threadId: thread.Value.Id,
            role: "user",
            content: question
        );
        var runResp = await persistentAgentsClient.Runs.CreateRunAsync(
            threadId: thread.Value.Id,
            assistantId: agentMetadata.Value.Id
        );

        var run = runResp.Value;

        while (run.Status == RunStatus.Queued || run.Status == RunStatus.InProgress)
        {
            await Task.Delay(500);
            run = (await persistentAgentsClient.Runs.GetRunAsync(thread.Value.Id, run.Id)).Value;
        }

        var agentMessage = string.Empty;
        await foreach (var msg in persistentAgentsClient.Messages.GetMessagesAsync(thread.Value.Id))
        {
            if (msg.Role != "assistant")
                continue;

            foreach (var item in msg.ContentItems)
            {
                if (item is MessageTextContent text)
                {
                    agentMessage += text.Text;
                }
            }
        }

        return agentMessage;
    }
}