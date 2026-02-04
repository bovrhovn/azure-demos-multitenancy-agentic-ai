using System.Text.Json.Serialization;

namespace MTOA.AgentId.Web;

public class AgentIdentity
{
    [JsonPropertyName("@odata.type")]
    public string @odata_type { get; set; } = "#microsoft.graph.agentIdentity";

    [JsonPropertyName("displayName")]
    public string? displayName { get; set; }

    [JsonPropertyName("agentIdentityBlueprintId")]
    public string? agentIdentityBlueprintId { get; set; }

    [JsonPropertyName("id")]
    public string? id { get; set; }

    [JsonPropertyName("sponsors@odata.bind")]
    public string[]? sponsorsOdataBind { get; set; }

    [JsonPropertyName("owners@odata.bind")]
    public string[]? ownersOdataBind { get; set; }
}


public sealed class CreateAgentIdentityRequest
{
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("agentIdentityBlueprintId")]
    public string? AgentIdentityBlueprintId { get; set; }

    [JsonPropertyName("sponsors@odata.bind")]
    public string[]? SponsorsOdataBind { get; set; }
}