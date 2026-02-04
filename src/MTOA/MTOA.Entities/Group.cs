namespace MTOA.Entities;

public class Group
{
    public required string GroupId { get; set; }
    public required string Name { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public DateTime DateCreated { get; set; }
    public required User User { get; set; }
    public List<LinkItem> LinkItems { get; set; } = [];
    public required Tenant Tenant { get; set; }
}