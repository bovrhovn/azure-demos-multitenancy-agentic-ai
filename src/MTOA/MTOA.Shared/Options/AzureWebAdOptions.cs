namespace MTOA.Shared.Options;

public class AzureWebAdOptions() : AzureAdOptions(WebSectionName)
{
    public const string WebSectionName = "AzureWebAd";
    public AzureWebClientCredentials[] ClientCredentials { get; set; } = [];
    public string CallbackPath { get; set; } = "/signin-oidc";
}

public class AzureWebClientCredentials
{
    public string SourceType { get; set; } = "ClientSecret";
    public required string ClientSecret { get; set; }
}