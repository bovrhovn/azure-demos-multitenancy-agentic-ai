using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MTOA.LinkGenerator.Pages.Info;

public class NoAccessPageModel(ILogger<NoAccessPageModel> logger) : PageModel
{
    public void OnGet() => logger.LogInformation("No access page loaded at {Time}.", DateTime.UtcNow);
}