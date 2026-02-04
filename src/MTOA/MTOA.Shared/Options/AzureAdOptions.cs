namespace MTOA.Shared.Options;

public class AzureAdOptions(string sectionName)
{
    public string SectionName => sectionName;
    public string Instance { get; set; } = "https://login.microsoftonline.com/";
    public string TenantId { get; set; } = "common";
    public required string ClientId { get; set; }
    public required string ClientSecret { get; set; }
}