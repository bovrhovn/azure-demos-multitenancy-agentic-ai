using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.Entities;
using MTOA.Interfaces.Read;

namespace MTOA.LinkGenerator.Pages.Groups;

public class DetailsPageModel(
    ILogger<DetailsPageModel> logger,
    IGroupReadRepository groupReadRepository) : PageModel
{
    public async Task<IActionResult> OnGet()
    {
        logger.LogInformation("Navigated to Group Details page for Id {Id}", Id);
        var result = await groupReadRepository.GetAsync(Id);
        if (!result.HasBeenFound)
        {
            logger.LogWarning("Group with Id {Id} not found.", Id);
            return RedirectToPage("/Info/NotFound");
        }

        CurrentGroup = result.Data!;
        logger.LogInformation("Group with Id {Id} found and loaded successfully.", Id);
        if (CurrentGroup.IsPublic)
        {
            logger.LogInformation("Group with Id {Id} is public and accessible.", Id);
            return Page();
        }

        //if it is not public, check if user is authenticated
        if (User.Identity is { IsAuthenticated: true })
        {
            logger.LogInformation("Group with Id {Id} is private but user is authenticated.", Id);
            return Page();
        }

        logger.LogInformation("Group with Id {Id} could not be accessed.", Id);
        return RedirectToPage("/Info/NoAccess");
    }

    [BindProperty] public required Group CurrentGroup { get; set; }
    [BindProperty(SupportsGet = true)] public required string Id { get; set; }
}