namespace MTOA.AgentId.Web;

public class AzureAdOptions
{
    public const string SectionName = "AzureAd";
    public string Instance { get; set; } = "https://login.microsoftonline.com/";
    public required string Domain { get; set; } 
    public required string TenantId { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public required string Scopes { get; set; }
    public required string SponsorId { get; set; }
}