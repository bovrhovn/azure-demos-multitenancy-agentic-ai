using System.ComponentModel;
using ModelContextProtocol.Server;

namespace MTOA.Agents.MCP.Tools;

[McpServerToolType]
public class LinkTool
{
    public record LinkInfo(string Title, string Description, string Url);

    private static readonly List<LinkInfo> LinkDatabase =
    [
        new LinkInfo("GitHub", "Code Hosting Platform", "https://www.github.com"),
        new LinkInfo("Microsoft", "Technology Company", "https://www.microsoft.com"),
        new LinkInfo("Azure", "Cloud platform", "https://www.azure.com"),
        new LinkInfo("AI", "Artifical intelligence", "https://www.azure.com"),
        new LinkInfo("Azure", "Cloud platform", "https://www.azure.com")
    ];

    [McpServerTool(Name = "get_links", Title = "Get all links")]
    [Description("Returns all list of links.")]
    public static LinkInfo[] GetAllLinks() => LinkDatabase.ToArray();

    [McpServerTool(Name = "get_link_for_tenant", Title = "Get link Info Based on TenantId")]
    [Description("Returns information about a link given its tenantid.")]
    public static LinkInfo GetLinkInfo(string tenantId)
    {
        if (tenantId == "1") return LinkDatabase[1];
        var random = new Random();
        return LinkDatabase[random.Next(LinkDatabase.Count - 1)];
    }
}