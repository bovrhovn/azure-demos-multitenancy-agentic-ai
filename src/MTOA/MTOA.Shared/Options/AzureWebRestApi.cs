namespace MTOA.Shared.Options;

public class AzureWebRestApi
{
    public const string  SectionName = "RestApi";
    public required string BaseUrl { get; set; }
    public required string[] Scopes { get; set; }
}