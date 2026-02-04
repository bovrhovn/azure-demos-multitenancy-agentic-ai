using MTOA.Agents.Helpers;
using Spectre.Console;

#region Environment Setup

AnsiConsole.Write(new Markup("[blue]Shared with AI agent and semantic caching[/]"));
AnsiConsole.WriteLine();
string[] options = [TenantInformation.ContosoId, TenantInformation.FabrikamId];
var tenantId = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Select [green]tenant[/]:")
        .PageSize(5)
        .AddChoices(options)
);
var tenantFactory = new TenantFactory(tenantId);
var instructions = tenantFactory.GetGeneralPrompt();

#endregion

var question = AnsiConsole.Ask<string>("Enter the question to ask the agent:");
var agent = new AgentFactory()
    .CreateAgentWithSearch(instructions);
AnsiConsole.Write(new Markup("[blue]Answer from the shared agent with RAG:[/]"));
AnsiConsole.WriteLine();
await foreach (var update in agent.RunStreamingAsync(question))
{
    AnsiConsole.Write(update.Text);
}

AnsiConsole.WriteLine(); AnsiConsole.WriteLine();

var hasConfirmed = await AnsiConsole.ConfirmAsync("Continue with Semantic caching?");
if (!hasConfirmed)
{
    AnsiConsole.WriteLine("You decided not to continue. Exiting...");
    return;
}

//use same approach, but with semantic caching and tools
var semanticAgent = new AgentFactory()
    .CreateChatClientWithSemanticMemory(tenantId);
AnsiConsole.Write(new Markup("[blue]Answer from the agent with semantic memory:[/]"));
AnsiConsole.WriteLine();
//add few responses
await AgentFactory.PopulateInMemoryStore(tenantId,
    new AgentFactory.LinkPayload("links about vrhovnik", "https://vrhovnik.net", 1.0),
    new AgentFactory.LinkPayload("links about vrhovnik", "https://blog.vrhovnik.net", 0.9),
    new AgentFactory.LinkPayload("links about vrhovnik", "https://somefakelink.com", 0.2),
    new AgentFactory.LinkPayload("AI links", "https://azure.com", 0.4),
    new AgentFactory.LinkPayload("general links", "https://bing.com", 0.2),
    new AgentFactory.LinkPayload("general links", "https://microsoft.com", 0.7),
    new AgentFactory.LinkPayload("AI links", "https://portal.azure.com", 0.3));

bool exitRequested = false;
while (!exitRequested)
{
    await foreach (var update in semanticAgent.RunStreamingAsync(question))
    {
        AnsiConsole.Write(update.Text);
    }

    AnsiConsole.WriteLine(); AnsiConsole.WriteLine();

    exitRequested = !await AnsiConsole.ConfirmAsync("Do you want to ask another question?");
    if (!exitRequested)
        question = AnsiConsole.Ask<string>("Enter the question to ask the agent:");
}