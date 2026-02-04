namespace MTOA.LinkGenerator.Api.Apis.Generation;

public class RequestLinkGeneration
{
    public required string Category { get; set; }
    public string[] Topics { get; set; } = [];
}