namespace MTOA.LinkGenerator.Api.Apis.Generation;

public class ResponseLinkGeneration
{
    public int Index { get; set; }
    public required string Title { get; set; }
    public required string LinkUrl { get; set; }
    public required string Description { get; set; }
    public required string DatePublished { get; set; }
}