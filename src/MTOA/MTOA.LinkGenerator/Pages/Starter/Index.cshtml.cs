using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Identity.Abstractions;
using MTOA.Interfaces.Read;
using MTOA.Shared.General;
using MTOA.Shared.Routes;

namespace MTOA.LinkGenerator.Pages.Starter;

public class IndexPageModel(
    ILogger<IndexPageModel> logger,
    ICategoryReadRepository categoryReadRepository,
    IDownstreamApi downstreamApi) : PageModel
{
    public void OnGet() => logger.LogInformation("Starter Index page visited at {Time}", DateTime.UtcNow);

    public async Task<IActionResult> OnGetCategories()
    {
        var categories = await categoryReadRepository.GetAsync();
        logger.LogInformation("Fetched {Count} categories at {Time}", categories.Count, DateTime.UtcNow);
        return new JsonResult(categories);
    }

    public async Task<IActionResult> OnGetRecommendations(string category)
    {
        logger.LogInformation("Getting recommendations for {Category}", category);
        var data = Array.Empty<string>();
        var relativeRoute = "/" + ApiRouteNames.AIBaseRoute + "/" +
                            ApiRouteNames.CategoryRecommendationsRoute +
                            "?category=" + Uri.EscapeDataString(category);
              
        var response = await downstreamApi.CallApiForUserAsync(
            GeneralStrings.DownStreamAPIName,
            options =>
            {
                options.HttpMethod = "GET";
                options.RelativePath = relativeRoute;
            });

        var rawResult = await response.Content.ReadAsStringAsync();
        if (response.IsSuccessStatusCode)
        {
            data = System.Text.Json.JsonSerializer.Deserialize<string[]>(rawResult) ?? [];
            logger.LogInformation("Received {Count} recommendations for {Category}",
                data.Length, category);
        }
        else
        {
            logger.LogError("Failed to get recommendations: {Status} - {Content}",
                response.StatusCode, rawResult);
        }

        return new JsonResult(data);
    }
}