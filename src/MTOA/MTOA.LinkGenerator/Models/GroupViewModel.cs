namespace MTOA.LinkGenerator.Models;

public class GroupViewModel
{
    public required string Name { get; set; }
    public string Description { get; set; } = string.Empty;
    public int LinkCount { get; set; } = 0;
    public required string GroupId { get; set; }
    public bool IsPublic { get; set; }
}