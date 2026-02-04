namespace MTOA.Entities;

public class LinkItem
{
    public required string LinkItemId { get; set; }
    public required string Name { get; set; }
    public required string SourceLink { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public DateTime LastUpdated { get; set; }
    public required Group Group { get; set; }
}