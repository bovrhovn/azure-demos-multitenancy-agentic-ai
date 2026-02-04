namespace MTOA.Entities;

public class LinkGenerationModel
{
    public required string Title { get; set; }
    public string Description { get; set; } = string.Empty;
    public required string Url { get; set; }
    public DateTime LastUpdated { get; set; }
}