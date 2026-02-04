namespace MTOA.Agents.Helpers;

public sealed class TenantInformation(string tenantId = "")
{
    public string TenantId { get; } = tenantId;

    public static string GetTenantInformation(string tenantId)
    {
        // In a real-world scenario, this method would retrieve tenant-specific information
        // from a database or an external service. Here, we return a placeholder string.
        return tenantId switch
        {
            "Contoso" => "Contoso is a SaaS company partnering with Microsoft, focusing only on Data and AI topics.",
            "Fabrikam" => "Fabrikam is System Integrator, working with companies, mostly Microsoft related," +
                          " on migrations, focusing only on Azure, specifically " +
                          "virtual machines, storage, containers, kubernetes and PaaS / FaaS services.",
            _ => "No specific information available, " +
                 "use general information as you would search with default search engine."
        };
    }

    public static string ContosoId => "Contoso";
    public static string FabrikamId => "Fabrikam";
}