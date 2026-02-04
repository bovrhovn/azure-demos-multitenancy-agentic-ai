using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MTOA.LinkGenerator.Pages.Search;

public class IndexPageModel(ILogger<IndexPageModel> logger) : PageModel
{
    public void OnGet() => logger.LogInformation("Search Index page accessed at {Time}", DateTime.UtcNow);
}