using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MTOA.LinkGenerator.Pages.Info;

public class PrivacyPageModel(ILogger<PrivacyPageModel> logger) : PageModel
{
    public void OnGet() => logger.LogInformation("Privacy Page Model OnGet called at {Time}", DateTime.UtcNow);
}