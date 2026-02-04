using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.Interfaces.General;

namespace MTOA.LinkGenerator.Pages.Groups;

[Authorize]
public class EditPageModel(ILogger<EditPageModel> logger, IGroupRepository groupRepository) : PageModel
{
    public void OnGet() => logger.LogInformation("Loading group edit page with {GroupId}", GroupId);
    [BindProperty(SupportsGet = true)]
    public required string GroupId { get; set; }

    public async Task<IActionResult> OnGetGroupDetail()
    {
        logger.LogInformation("Getting group {GroupId} from database", GroupId);
        var group = await groupRepository.GetAsync(GroupId);
        return new JsonResult(group.Data);
    }
}