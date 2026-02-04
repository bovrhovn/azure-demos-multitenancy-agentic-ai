using MTOA.Shared.Routes;

namespace MTOA.LinkGenerator.Api.Apis.Groups;

public static class GroupApiGroup
{
    public static RouteGroupBuilder MapGroupApis(this RouteGroupBuilder group)
    {
        group.MapPost($"/{ApiRouteNames.AddOrUpdateGroupRoute}",
                GroupApis.SavingGroupAsync)
            .WithSummary("Save a group using the group service.")
            .WithDescription("Saves a group using the configured group service to the database.")
            .WithName("SavingGroupAsync")
            .WithTags("groups", "add", "post");
        group.MapPost($"/{ApiRouteNames.AddLinkToGroupRoute}",
                GroupApis.AddingLinkToGroupAsync)
            .WithSummary("Add a link to a group using the group service.")
            .WithDescription("Adds a link to a group using the configured group service to the database.")
            .WithName("AddingLinkToGroupAsync")
            .WithTags("groups", "add", "link", "post");
        return group;
    }
}