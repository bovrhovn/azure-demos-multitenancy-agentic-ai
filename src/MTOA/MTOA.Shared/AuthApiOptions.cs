namespace MTOA.Shared;

public class AuthApiOptions
{
    public const string SectionName = "AuthApi";
    public const string ApiKeyHeaderName = "X-API-KEY";
    public required string ApiKey { get; set; }
}