using Microsoft.AspNetCore.Mvc;
using MTOA.Interfaces.Generation;

namespace MTOA.LinkGenerator.Api.Apis.Recommendations;

public static class RecommendationApis
{
    public static async Task<IResult> LoadCategoriesRecommendationsAsync(
        [FromServices] IRecommendationService recommendationService,
        [FromServices] ILogger logger,
        [FromQuery] string category)
    {
        logger.LogInformation("Loading recommendations for category: {Category}", category);
        var prompt = "Provide technical term recommendations for the category: " + category;
        var recommendations = await recommendationService.GetRecommendationsAsync(prompt);
        return Results.Ok(recommendations);
    }
}