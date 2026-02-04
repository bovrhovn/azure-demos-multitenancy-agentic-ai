using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.Entities;
using MTOA.Interfaces.General;
using MTOA.LinkGenerator.Helpers;

namespace MTOA.LinkGenerator.Pages.Groups;

public class DeletePageModel(ILogger<DeletePageModel> logger, IGroupRepository groupRepository) : PageModel
{
    public async Task<IActionResult> OnGet()
    {
        logger.LogInformation("Groups Delete OnGet called at {Time}", DateTime.UtcNow);
        var group = await groupRepository.GetAsync(GroupId);
        if (!group.HasBeenFound)
        {
            logger.LogWarning("Group with GroupId {GroupId} not found", GroupId);
            return RedirectToPage("/Info/NotFound");
        }
        GroupToDelete = group.Data!;
        logger.LogInformation("Group to delete loaded with GroupId {GroupId}", GroupId);
        return Page();
    }
    
    public async Task<IActionResult> OnPostAsync()
    {
        logger.LogInformation("Groups Delete OnPostAsync called at {Time}", DateTime.UtcNow);
        var deleteResult = await groupRepository.DeleteAsync(GroupToDelete.GroupId);
        if (!deleteResult.IsSuccess)
        {
            logger.LogError("Failed to delete Group with GroupId {GroupId}", GroupToDelete.GroupId);
            TempData[StringHelper.MessageInfo] = "An error occurred while trying to delete the group.";
            return Page();
        }
        logger.LogInformation("Group with GroupId {GroupId} deleted successfully", GroupToDelete.GroupId);
        return RedirectToPage("/Groups/Index");
    }

    [BindProperty(SupportsGet =  true)]
    public required string GroupId { get; set; }
    [BindProperty]
    public required Group GroupToDelete { get; set; }
}