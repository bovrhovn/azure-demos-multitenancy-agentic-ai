using Microsoft.AspNetCore.Mvc;
using MTOA.Interfaces.General;
using MTOA.Interfaces.Read;

namespace MTOA.LinkGenerator.Api.Apis.Search;

public static class SearchApis
{
    public static async Task<IResult> SearchLinkAsync(
        [FromServices] IGroupReadRepository groupReadRepository,
        [FromServices] ILogger logger,
        [FromQuery] string query)
    {
        logger.LogInformation("Searching {Query} from database", query);
        var results = await groupReadRepository.SearchAsync(query);
        logger.LogInformation("Found {Count} results", results.Count);
        var list = new List<SearchResponse>();
        foreach (var result in results) //go through each group result
        {
            var groupName = result.Name + "(" + result.LinkItems.Count + ")";
            var isPublic = result.IsPublic;
            var groupId = result.GroupId;
            foreach (var currentLink in result.LinkItems) //go through each link in the group
            {
                list.Add(new SearchResponse
                {
                    Id = currentLink.LinkItemId,
                    Title = currentLink.Name,
                    Description = currentLink.Description,
                    Url = currentLink.SourceLink,
                    IsPublic = isPublic,
                    GroupName = groupName,
                    GroupId = groupId,
                    LastUpdated = currentLink.LastUpdated.ToShortDateString()
                });
            }
        }

        return Results.Ok(list);
    }
}