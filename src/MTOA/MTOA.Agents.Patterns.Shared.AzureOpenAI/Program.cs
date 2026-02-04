using Microsoft.Extensions.AI;
using MTOA.Agents.Helpers;
using Spectre.Console;

AnsiConsole.Write(new Markup("[blue]Single Shared AzureOpen AI agent with tenant context[/]"));
AnsiConsole.WriteLine();
string[] options = [TenantInformation.ContosoId, TenantInformation.FabrikamId];
var tenantId = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Select [green]tenant[/]:")
        .PageSize(5)
        .AddChoices(options));
var tenantFactory = new TenantFactory(tenantId);
var personalizedPrompts = tenantFactory.GetGeneralPrompt();
var question = AnsiConsole.Ask<string>("Enter the question to ask the agent:");
var promptClient = new AgentFactory()
    .CreateChatClient();
var agent = promptClient
    .CreateAIAgent(instructions: personalizedPrompts);
var answer = await agent.RunAsync(question);
AnsiConsole.Write(new Markup("[blue]Answer from the prompt context agent:[/]"));
AnsiConsole.WriteLine();
AnsiConsole.WriteLine(answer.Text);
AnsiConsole.WriteLine("Continuing with tools enabled agent...");
var toolsEnabledAgent = await new AgentFactory()
    .CreateChatClientWithTools(tenantId);
var toolAnswer = await toolsEnabledAgent.RunAsync(question);
AnsiConsole.Write(new Markup("[blue]Answer from the tools enabled agent:[/]"));
AnsiConsole.WriteLine();
AnsiConsole.WriteLine(toolAnswer.Text);
