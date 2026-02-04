namespace MTOA.LinkGenerator.Api.Apis.Groups;

public class RequestSaveGroup
{
    public string GroupId { get; set; } = string.Empty;
    public required string Name { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public required string UserId { get; set; }
    public List<RequestSaveGroupLinkItem> LinkItems { get; set; } = [];
}

public class RequestSaveGroupLinkItem
{
    public required string Title { get; set; }
    public required string LinkUrl { get; set; }
    public string Description { get; set; } = string.Empty;
    public required string DatePublished { get; set; }
}