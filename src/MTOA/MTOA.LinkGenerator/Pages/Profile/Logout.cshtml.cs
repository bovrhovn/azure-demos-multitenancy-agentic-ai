using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.LinkGenerator.User;

namespace MTOA.LinkGenerator.Pages.Profile;

[Authorize]
public class LogoutPageModel(ILogger<LogoutPageModel> logger, IUserDataContext userDataContext) : PageModel
{
    public void OnGet() => logger.LogInformation("User requested logout at {Time}.", DateTime.UtcNow);

    public async Task<IActionResult> OnPostAsync()
    {
        logger.LogInformation("User requested logout at {Time}.", DateTime.UtcNow);
        await userDataContext.LogOutAsync();
        return RedirectToPage("/Profile/Login", new { area = "" });
    }
}