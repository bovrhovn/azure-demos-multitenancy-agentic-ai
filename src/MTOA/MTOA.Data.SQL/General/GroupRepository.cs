using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Data.SQL.Read;
using MTOA.Entities;
using MTOA.Interfaces.General;

namespace MTOA.Data.SQL.General;

public class GroupRepository(IDbConnection currentDbConnection, ITenantContext groupTenantContext, ILogger groupLogger)
    : GroupReadRepository(currentDbConnection, groupTenantContext, groupLogger), IGroupRepository
{
    private readonly IDbConnection currentDbConnection = currentDbConnection;
    private readonly ILogger groupLogger = groupLogger;
    private readonly ITenantContext _groupTenantContext = groupTenantContext;

    public async Task<OperationStatus<Group>> AddAsync(Group groupOfLinks)
    {
        groupLogger.LogInformation("Adding new Group with Name: {GroupName}", groupOfLinks.Name);
        var tenantId = groupOfLinks.Tenant.TenantId;
        if (string.IsNullOrEmpty(tenantId))
        {
            groupLogger.LogWarning("TenantId is null or empty. Adding context aware tenant id.");
            tenantId = _groupTenantContext.TenantId;
        }
        var query = "INSERT INTO Groups (Name, Description, DateCreated, IsPublic, UserId, TenantId) " +
                    "VALUES (@name, @desc,@dc,@isPublic,@userId, @tenantId); SELECT CAST(SCOPE_IDENTITY() as int);";
        try
        {
            var groupId = await currentDbConnection.QuerySingleAsync<int>(query, new
            {
                name = groupOfLinks.Name,
                desc = groupOfLinks.Description,
                dc = DateTime.Now,
                isPublic = groupOfLinks.IsPublic,
                userId = groupOfLinks.User.UserId,
                tenantId
            });
            groupOfLinks.GroupId = groupId.ToString();
            groupLogger.LogInformation("New Group inserted with GroupId {GroupId}.", groupId);

            foreach (var linkItem in groupOfLinks.LinkItems)
            {
                query = "INSERT INTO LinkItems (Name, Description, SourceLink, LastUpdated, GroupId, DateCreated) " +
                        "VALUES (@name, @desc, @sourceLink, @lastUpdated, @groupId, @dateCreated); " +
                        "SELECT CAST(SCOPE_IDENTITY() as int);";
                var linkItemId = await currentDbConnection.QuerySingleAsync<int>(query, new
                {
                    name = linkItem.Name,
                    desc = linkItem.Description,
                    sourceLink = linkItem.SourceLink,
                    lastUpdated = linkItem.LastUpdated,
                    groupId,
                    dateCreated = DateTime.Now
                });
                linkItem.LinkItemId = linkItemId.ToString();
                groupLogger.LogInformation("Inserted LinkItem with LinkItemId {LinkItemId} for GroupId {GroupId}.",
                    linkItemId, groupId);
            }

            return new OperationStatus<Group>
            {
                IsSuccess = true,
                Message = $"Group {groupOfLinks.Name} inserted successfully.",
                Data = groupOfLinks
            };
        }
        catch (Exception e)
        {
            groupLogger.LogError(e.Message);
            return new OperationStatus<Group>
            {
                IsSuccess = false,
                Message = "Error inserting Group: " + e.Message,
                Data = groupOfLinks
            };
        }
    }

    public async Task<OperationStatus<Group>> UpdateAsync(Group linkGroup)
    {
        groupLogger.LogInformation("Updating Group with GroupId {GroupId}", linkGroup.GroupId);
        try
        {
            var tenantId = linkGroup.Tenant.TenantId;
            var query = "UPDATE Groups SET Name = @name, Description = @desc, IsPublic = @isPublic " +
                        "WHERE GroupId = @groupId AND TenantId = @tenantId";
            await currentDbConnection.ExecuteAsync(query, new
            {
                name = linkGroup.Name,
                desc = linkGroup.Description,
                isPublic = linkGroup.IsPublic,
                groupId = linkGroup.GroupId,
                tenantId
            });
            //deleting existing link items
            query = "DELETE FROM LinkItems WHERE GroupId = @groupId";
            groupLogger.LogInformation("Deleting existing LinkItems for GroupId {GroupId}", linkGroup.GroupId);
            await currentDbConnection.ExecuteAsync(query, new { groupId = linkGroup.GroupId });
            //inserting updated link items
            foreach (var linkItem in linkGroup.LinkItems)
            {
                query = "INSERT INTO LinkItems (Name, Description, SourceLink, LastUpdated, GroupId, DateCreated) " +
                        "VALUES (@name, @desc, @sourceLink, @lastUpdated, @groupId, @dateCreated); " +
                        "SELECT CAST(SCOPE_IDENTITY() as int);";
                var linkItemId = await currentDbConnection.QuerySingleAsync<int>(query, new
                {
                    name = linkItem.Name,
                    desc = linkItem.Description,
                    sourceLink = linkItem.SourceLink,
                    lastUpdated = linkItem.LastUpdated,
                    groupId = linkGroup.GroupId,
                    dateCreated = DateTime.Now
                });
                linkItem.LinkItemId = linkItemId.ToString();
                groupLogger.LogInformation("Inserted LinkItem with LinkItemId {LinkItemId} for GroupId {GroupId}.",
                    linkItemId, linkGroup.GroupId);
            }

            groupLogger.LogInformation("Group with GroupId {GroupId} updated successfully.", linkGroup.GroupId);
            //getting updated group back
            var freshData = await GetAsync(linkGroup.GroupId);
            return new OperationStatus<Group>
            {
                IsSuccess = true,
                Message = "Group updated successfully.",
                Data = freshData.Data
            };
        }
        catch (Exception e)
        {
            groupLogger.LogError(e.Message);
            return new OperationStatus<Group>
            {
                IsSuccess = false,
                Message = "Error updating Group: " + e.Message,
                Data = linkGroup
            };
        }
    }

    public async Task<OperationStatus<Group>> DeleteAsync(string id)
    {
        groupLogger.LogInformation("Deleting Group with GroupId {GroupId}", id);
        var query = "DELETE FROM LinkItems WHERE GroupId = @groupId";
        try
        {
            groupLogger.LogInformation("Deleting associated LinkItems for GroupId {GroupId}", id);
            await currentDbConnection.ExecuteAsync(query, new { groupId = id });
            groupLogger.LogInformation("Associated LinkItems for GroupId {GroupId} deleted successfully.", id);
            query = "DELETE FROM Groups WHERE GroupId = @groupId";
            groupLogger.LogInformation("Deleting Group with GroupId {GroupId}", id);
            var rowsAffected = await currentDbConnection.ExecuteAsync(query, new { groupId = id });
            if (rowsAffected == 0)
            {
                groupLogger.LogWarning("No Group found with GroupId {GroupId} to delete.", id);
                return new OperationStatus<Group>
                {
                    IsSuccess = false,
                    Message = "No Group found to delete.",
                    Data = null
                };
            }

            groupLogger.LogInformation("Group with GroupId {GroupId} deleted successfully.", id);
            return new OperationStatus<Group>
            {
                IsSuccess = true,
                Message = "Group deleted successfully.",
                Data = null
            };
        }
        catch (Exception e)
        {
            groupLogger.LogError(e.Message);
            return new OperationStatus<Group>
            {
                IsSuccess = false,
                Message = "Error deleting Group: " + e.Message,
                Data = null
            };
        }
    }

    public async Task<OperationStatus<LinkItem>> AddLinkToGroupAsync(LinkItem linkItem)
    {
        var groupId = linkItem.Group.GroupId;
        groupLogger.LogInformation("Adding LinkItem with SourceLink {SourceLink} to GroupId {GroupId}",
            linkItem.SourceLink, groupId);
        var query = "INSERT INTO LinkItems (Name, Description, SourceLink, LastUpdated, GroupId, DateCreated) " +
                    "VALUES (@name, @desc, @sourceLink, @lastUpdated, @groupId, @dateCreated); " +
                    "SELECT CAST(SCOPE_IDENTITY() as int);";
        try
        {
            var linkItemId = await currentDbConnection.QuerySingleAsync<int>(query, new
            {
                name = linkItem.Name,
                desc = linkItem.Description,
                sourceLink = linkItem.SourceLink,
                lastUpdated = linkItem.LastUpdated,
                groupId,
                dateCreated = DateTime.Now
            });
            linkItem.LinkItemId = linkItemId.ToString();
            groupLogger.LogInformation("New link item inserted to group {GroupId} with Link Id {LinkItemId}.", groupId,
                linkItemId);
            return new OperationStatus<LinkItem>
            {
                IsSuccess = true,
                Message = $"LinkItem with id {linkItemId} inserted successfully to GroupId {groupId}.",
                Data = linkItem
            };
        }
        catch (Exception e)
        {
            groupLogger.LogError(e.Message);
            return new OperationStatus<LinkItem>
            {
                IsSuccess = false,
                Message = "Error inserting LinkItem: " + e.Message,
                Data = linkItem
            };
        }
    }
}