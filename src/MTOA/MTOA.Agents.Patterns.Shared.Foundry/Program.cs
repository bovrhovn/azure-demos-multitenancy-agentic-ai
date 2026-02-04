using MTOA.Agents.Helpers;
using Spectre.Console;

AnsiConsole.Write(new Markup("[/blue]Single Shared foundry agent with tenant context[/]"));
AnsiConsole.WriteLine();

string[] options = [TenantInformation.ContosoId, TenantInformation.FabrikamId];
var tenantId = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Select [green]tenant[/]:")
        .PageSize(5)
        .AddChoices(options)
);
var question = AnsiConsole.Ask<string>("Enter the question to ask the agent:");
var agentResponse = await new AgentFoundryAIFactory()
    .AskAnAgent(tenantId, question);
AnsiConsole.Write(new Markup("[/blue]Answer from the foundry agent:[/]"));
AnsiConsole.WriteLine();
AnsiConsole.WriteLine(agentResponse);