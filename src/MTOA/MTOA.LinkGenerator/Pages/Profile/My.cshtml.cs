using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.Entities;
using MTOA.Interfaces.General;
using MTOA.Interfaces.Read;
using MTOA.LinkGenerator.Helpers;
using MTOA.LinkGenerator.User;

namespace MTOA.LinkGenerator.Pages.Profile;

[Authorize]
public class MyPageModel(
    ILogger<MyPageModel> logger,
    ISettingsService settingsService,
    IUserDataContext userDataContext,
    IGroupReadRepository groupReadRepository) : PageModel
{
    public async Task OnGetAsync()
    {
        logger.LogInformation("Settings OnGet called at {Time}", DateTime.UtcNow);
        var currentUser = userDataContext.GetCurrentUser();
        var settings = await settingsService.GetAsync(currentUser.UserId);
        UserAppSettings = settings.Data!;
        logger.LogInformation("UserAppSettings loaded for user {UserId}", currentUser.UserId);
    }

    public async Task<RedirectToPageResult> OnPostAsync(AppSettings userSettings)
    {
        logger.LogInformation("Settings OnPost called at {Time}", DateTime.UtcNow);
        await settingsService.UpdateAsync(userSettings);
        logger.LogInformation("UserAppSettings with {AppSettingsId} updated", userSettings.AppSettingsId);
        TempData[StringHelper.MessageInfo] = "Settings updated successfully.";
        return RedirectToPage("/Profile/My");
    }

    public async Task<IActionResult> OnGetGroups()
    {
        var currentUser = userDataContext.GetCurrentUser();
        var currentUserUserId = currentUser.UserId;
        logger.LogInformation("Get groups for user {UserId} called at {Time}", currentUserUserId, DateTime.UtcNow);
        var userGroups = await groupReadRepository.GetForUserAsync(currentUserUserId);
        if (!userGroups.HasBeenFound)
        {
            logger.LogInformation("Found {GroupCount} groups for user {UserId}", userGroups.Data!.Count,
                currentUserUserId);
            return new JsonResult(Array.Empty<Group>());
        }

        logger.LogInformation("No groups found for user {UserId}", currentUserUserId);
        return new JsonResult(userGroups.Data!.Select(currentGroup => new
        {
            currentGroup.IsPublic,
            currentGroup.GroupId,
            currentGroup.Name,
            currentGroup.Description,
            LinkCount = currentGroup.LinkItems.Count
        }));
    }

    [BindProperty] public required AppSettings UserAppSettings { get; set; }
}