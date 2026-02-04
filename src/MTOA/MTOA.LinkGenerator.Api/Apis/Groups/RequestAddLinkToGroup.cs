namespace MTOA.LinkGenerator.Api.Apis.Groups;

public class RequestAddLinkToGroup
{
    public string LinkItemId { get; set; } = string.Empty;
    public required string Name { get; set; }
    public required string SourceLink { get; set; }
    public required string GroupId { get; set; }
}