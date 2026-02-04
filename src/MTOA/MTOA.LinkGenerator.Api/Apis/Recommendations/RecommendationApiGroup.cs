using MTOA.Shared.Routes;

namespace MTOA.LinkGenerator.Api.Apis.Recommendations;

public static class RecommendationApiGroup
{
    public static RouteGroupBuilder MapDataRecommendationApis(this RouteGroupBuilder group)
    {
        group.MapGet($"/{ApiRouteNames.CategoryRecommendationsRoute}",
                RecommendationApis.LoadCategoriesRecommendationsAsync)
            .Produces<string[]>()
            .WithSummary("get recommendations based on provided data")
            .WithDescription("get recommendations from Azure OpenAI based on provided category in string array.")
            .WithName("GetRecommendationsAsync")
            .WithTags("AI", "recommendations", "get");
        return group;
    }
}