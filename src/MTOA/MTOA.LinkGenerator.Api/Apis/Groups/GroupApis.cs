using Microsoft.AspNetCore.Mvc;
using MTOA.Entities;
using MTOA.Interfaces.General;
using MTOA.Interfaces.Generation;

namespace MTOA.LinkGenerator.Api.Apis.Groups;

public static class GroupApis
{
    public static async Task<IResult> SavingGroupAsync(
        [FromServices] IGroupRepository groupRepository,
        [FromServices] ITenantContext tenantContext,
        [FromServices] ILogger logger,
        [FromBody] RequestSaveGroup requestSaveGroup)
    {
        logger.LogInformation("Saving group information {Name}", requestSaveGroup.Name);
        var tenant = new Tenant
        {
            TenantId = tenantContext.TenantId,
            Name = string.Empty
        };
        var user = new User
        {
            UserId = requestSaveGroup.UserId,
            Email = "noreply@contoso.com",
            SignedInTenant = tenant
        };

        var linkItems = new List<LinkItem>();
        foreach (var item in requestSaveGroup.LinkItems)
        {
            linkItems.Add(new LinkItem
            {
                Name = item.Title,
                SourceLink = item.LinkUrl,
                Description = item.Description,
                LastUpdated = DateTime.Parse(item.DatePublished),
                DateCreated = DateTime.Now,
                LinkItemId = "",
                Group = new Group
                {
                    GroupId = requestSaveGroup.GroupId,
                    Name = requestSaveGroup.Name,
                    User = user,
                    Tenant = tenant
                }
            });
        }

        var groupData = new Group
        {
            GroupId = string.Empty,
            Name = requestSaveGroup.Name,
            Description = requestSaveGroup.Description,
            IsPublic = requestSaveGroup.IsPublic,
            DateCreated = DateTime.UtcNow,
            User = user,
            LinkItems = linkItems,
            Tenant = tenant
        };
        var result = OperationStatus<Group>.Failed(groupData, "Operation not performed");
        if (string.IsNullOrEmpty(requestSaveGroup.GroupId))
        {
            logger.LogInformation("Adding new group {Name}", requestSaveGroup.Name);
            result = await groupRepository.AddAsync(groupData);
            logger.LogInformation("Add operation for group {Name} completed with status {Status}",
                requestSaveGroup.Name, result.IsSuccess);
        }
        else
        {
            logger.LogInformation("Updating group {GroupId}", requestSaveGroup.GroupId);
            var groupToUpdate = await groupRepository.GetAsync(requestSaveGroup.GroupId);
            if (!groupToUpdate.HasBeenFound)
            {
                logger.LogWarning("Group {GroupId} not found for update", requestSaveGroup.GroupId);
                return Results.BadRequest();
            }

            logger.LogInformation("Mapping updated data to group {GroupId}", requestSaveGroup.GroupId);
            groupData = groupToUpdate.Data!;
            groupData.Name = requestSaveGroup.Name;
            groupData.Description = requestSaveGroup.Description;
            groupData.IsPublic = requestSaveGroup.IsPublic;
            groupData.User = user;
            groupData.LinkItems.Clear();
            foreach (var item in linkItems)
            {
                item.DateCreated = DateTime.Now;
                groupData.LinkItems.Add(item);
            }

            result = await groupRepository.UpdateAsync(
                groupData);
            logger.LogInformation("Update operation for group {GroupId} completed with status {Status}",
                requestSaveGroup.GroupId, result.IsSuccess);
        }

        return result.IsSuccess ? Results.Ok() : Results.BadRequest();
    }

    public static async Task<IResult> AddingLinkToGroupAsync(
        [FromServices] IGroupRepository groupRepository,
        [FromServices] ITenantContext tenantContext,
        [FromServices] ILinkGenerationService linkGenerationService,
        [FromServices] ILogger logger,
        [FromBody] RequestAddLinkToGroup requestAddLinkToGroup)
    {
        logger.LogInformation("Adding link {Url} to group {GroupId}", requestAddLinkToGroup.SourceLink,
            requestAddLinkToGroup.GroupId);
        
        var tenant = new Tenant
        {
            TenantId = tenantContext.TenantId,
            Name = string.Empty
        };
        
        var summary = await linkGenerationService.GenerateSummaryAsync(requestAddLinkToGroup.SourceLink);
        
        var linkItem = new LinkItem
        {
            Name = requestAddLinkToGroup.Name,
            SourceLink = requestAddLinkToGroup.SourceLink,
            DateCreated = DateTime.Now,
            LastUpdated = DateTime.Now,
            Description = summary,
            LinkItemId = string.Empty,
            Group = new Group
            {
                GroupId = requestAddLinkToGroup.GroupId,
                Name = "",
                User = new User
                {
                    UserId = string.Empty,
                    Email = "contoso@email.com",
                    SignedInTenant = tenant
                },
                Tenant = tenant
            }
        };
        var groupResult = await groupRepository.AddLinkToGroupAsync(linkItem);
        if (!groupResult.IsSuccess)
        {
            logger.LogWarning("Failed to add link {Url} to group {GroupId}", requestAddLinkToGroup.SourceLink,
                requestAddLinkToGroup.GroupId);
            return Results.BadRequest();
        }

        var addedData = groupResult.Data!;
        logger.LogInformation("Successfully added link {Url} to group {GroupId}", requestAddLinkToGroup.SourceLink,
            requestAddLinkToGroup.GroupId);
        return Results.Ok(addedData);
    }
}