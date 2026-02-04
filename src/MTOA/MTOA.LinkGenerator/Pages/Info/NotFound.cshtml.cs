using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MTOA.LinkGenerator.Pages.Info;

public class NotFoundPageModel(ILogger<NotFoundPageModel> logger) : PageModel
{
    public void OnGet() => logger.LogInformation("NotFound OnGet called at {Time}", DateTime.UtcNow);
}