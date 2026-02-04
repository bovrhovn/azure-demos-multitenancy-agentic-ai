namespace MTOA.Entities;

public class Category
{
    public required string CategoryId { get; set; }
    public required string Name { get; set; }
    public required Tenant Tenant { get; set; }
}