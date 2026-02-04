using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.Interfaces.Read;

namespace MTOA.LinkGenerator.Pages.Starter;

public class IndexPageModel(ILogger<IndexPageModel> logger, ICategoryReadRepository categoryReadRepository) : PageModel
{
    public void OnGet() => logger.LogInformation("Starter Index page visited at {Time}", DateTime.UtcNow);

    public async Task<IActionResult> OnGetCategories()
    {
        var categories = await categoryReadRepository.GetAsync();
        logger.LogInformation("Fetched {Count} categories at {Time}", categories.Count, DateTime.UtcNow);
        return new JsonResult(categories);
    }
}