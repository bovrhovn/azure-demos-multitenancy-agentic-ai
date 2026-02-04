using System.Collections.Immutable;

namespace MTOA.Entities;

public class User
{
    public required string UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public required string Email { get; set; }
    public DateTime DateCreated { get; set; }
    public ImmutableList<Tenant> Tenants { get; set; } = [];
    public required Tenant SignedInTenant { get; set; }
}