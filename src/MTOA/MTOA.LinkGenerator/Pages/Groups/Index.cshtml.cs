using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.Interfaces.Read;
using MTOA.LinkGenerator.Models;

namespace MTOA.LinkGenerator.Pages.Groups;

[Authorize]
public class IndexPageModel(ILogger<IndexPageModel> logger, IGroupReadRepository groupRepository) : PageModel
{
    public void OnGet() => logger.LogInformation("Links Index Page accessed at {Time}.", DateTime.UtcNow);

    public async Task<IActionResult> OnGetGroups()
    {
        var groups = await groupRepository.GetAsync();
        var list = new List<GroupViewModel>();
        foreach (var group in groups)
        {
            list.Add(new GroupViewModel
            {
                GroupId = group.GroupId,
                Name = group.Name,
                Description = group.Description,
                LinkCount = group.LinkItems.Count,
                IsPublic = group.IsPublic
            });
        }
        logger.LogInformation("Fetched {Count} groups at {Time}", list.Count, DateTime.UtcNow);
        return new JsonResult(list);
    }
}