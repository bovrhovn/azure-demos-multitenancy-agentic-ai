namespace MTOA.AgentId.Web;

public class AzureOpenAIOptions
{
    public const string SectionName = "AzureOpenAI";
    public required string Endpoint { get; set; }
    public string DeploymentName { get; set; } = "gpt-4.1";
}