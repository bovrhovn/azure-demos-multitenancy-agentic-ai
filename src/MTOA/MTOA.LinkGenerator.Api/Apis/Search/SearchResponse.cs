namespace MTOA.LinkGenerator.Api.Apis.Search;

public class SearchResponse
{
    public required string Id { get; set; }
    public required string Title { get; set; }
    public required string Url { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public required string GroupName { get; set; }
    public required string GroupId { get; set; }
    public string LastUpdated { get; set; } = DateTime.Now.ToShortDateString();
}
