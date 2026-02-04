using MTOA.Shared.Routes;

namespace MTOA.LinkGenerator.Api.Apis.Search;

public static class SearchApiGroup
{
    public static RouteGroupBuilder MapSearchApi(this RouteGroupBuilder group)
    {
        group.MapGet($"/{ApiRouteNames.SearchLinkRoute}",
                SearchApis.SearchLinkAsync)
            .WithSummary("Searches for links based on the provided query.")
            .WithDescription("This endpoint allows users to search for links in the database using a query string.")
            .WithName("SearchLinkAsync")
            .WithTags("Search", "links", "get");
        return group;
    }
}