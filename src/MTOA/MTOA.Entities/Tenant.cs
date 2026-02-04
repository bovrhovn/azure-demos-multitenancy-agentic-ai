namespace MTOA.Entities;

public class Tenant
{
    public required string TenantId { get; set; }
    public required string Name { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<User> Users { get; set; } = [];
}