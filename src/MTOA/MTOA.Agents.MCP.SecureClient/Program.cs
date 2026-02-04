using Azure.Core;
using Azure.Identity;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using MTOA.Agents.Helpers;
using Spectre.Console;

#region Environment Setup

AnsiConsole.Write(new Markup("[blue]Calling MCP protected by Entra ID[/]"));
AnsiConsole.WriteLine();
var appId = Environment.GetEnvironmentVariable("MCP_APP_ID");
ArgumentException.ThrowIfNullOrEmpty(appId);
var appServiceUrl = Environment.GetEnvironmentVariable("MCP_APP_SERVICE_URL");
ArgumentException.ThrowIfNullOrEmpty(appServiceUrl);
var scope = Environment.GetEnvironmentVariable("SCOPE");
ArgumentException.ThrowIfNullOrEmpty(scope);

string[] options = [TenantInformation.ContosoId, TenantInformation.FabrikamId];
var tenantId = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Select [green]tenant[/]:")
        .PageSize(5)
        .AddChoices(options)
);

#endregion

var credential = new DefaultAzureCredential();
//"api://<APP_REG_CLIENT_ID>/user_impersonation"
string[] scopes = [scope]; // or api://<id>/.default
AccessToken token = await credential.GetTokenAsync(new TokenRequestContext(scopes));
AnsiConsole.Write(new Markup("[blue]Acquiring token from Entra ID[/]"));
var transport = new HttpClientTransport(new HttpClientTransportOptions
{
    Name = "MCP hosted on App Service",
    Endpoint = new Uri(appServiceUrl),
    AdditionalHeaders = new Dictionary<string, string>
    {
        ["Authorization"] = $"Bearer {token.Token}"
    }
});
var mcpClient = await McpClient.CreateAsync(transport);
var tools = await mcpClient.ListToolsAsync();
AnsiConsole.Write(new Markup("[blue]Tools available[/]"));
foreach (var mcpClientTool in tools)
{
    AnsiConsole.WriteLine($"{mcpClientTool.Name} - {mcpClientTool.Description}");
}
var question = AnsiConsole.Ask<string>("Enter the question to ask the agent:");
AnsiConsole.Write(new Markup("[blue]Creating agent with MCP tools[/]"));
AnsiConsole.WriteLine();
var personalizedPrompts = new TenantFactory(tenantId).GetGeneralPrompt();
var promptClient = new AgentFactory()
    .CreateChatClient();
var agent = promptClient
    .CreateAIAgent(
        instructions:
        personalizedPrompts,
        tools: [.. tools]
    );

var answer = await agent.RunAsync(question);
AnsiConsole.Write(new Markup("[/blue]Answer from the prompt context agent:[/]"));
AnsiConsole.WriteLine();
AnsiConsole.WriteLine(answer.Text);