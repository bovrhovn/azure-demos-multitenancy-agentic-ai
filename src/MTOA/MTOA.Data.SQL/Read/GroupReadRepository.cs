using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Entities;
using MTOA.Interfaces.General;
using MTOA.Interfaces.Read;

namespace MTOA.Data.SQL.Read;

public class GroupReadRepository(IDbConnection currentDbConnection, ITenantContext tenantContext, ILogger groupLogger)
    : IGroupReadRepository
{
    public async Task<ReturnObject<Group>> GetAsync(string id)
    {
        groupLogger.LogInformation("Getting Group from database with id {SearchTerm}.", id);
        var query = "SELECT g.GroupId, g.Name, g.Description, g.DateCreated, g.IsPublic, g.TenantId " +
                    "FROM Groups g WHERE g.GroupId = @id;" +
                    "SELECT p.UserId, p.FullName, p.Email, p.DateCreated " +
                    "FROM Users p JOIN Groups GG on GG.UserId=p.UserId " +
                    "WHERE GG.GroupId = @id;" +
                    "SELECT L.LinkItemId, L.Name, L.Description, L.SourceLink, " +
                    "L.LastUpdated, L.GroupId, L.DateCreated " +
                    "FROM LinkItems L JOIN Groups hh on hh.GroupId=L.GroupId " +
                    "WHERE hh.GroupId = @id;" +
                    "SELECT T.Tenantid, T.Name, T.Description " +
                    "FROM Tenants T JOIN Groups GGG on GGG.TenantId=T.TenantId " +
                    "WHERE GGG.GroupId = @id;";
        try
        {
            var grid = await currentDbConnection.QueryMultipleAsync(query, new { id });
            var linkGroupDetails = grid.ReadFirstOrDefault<Group>()!;
            linkGroupDetails.User = grid.ReadFirstOrDefault<User>()!;
            linkGroupDetails.LinkItems = grid.Read<LinkItem>().ToList();
            linkGroupDetails.Tenant = grid.ReadFirstOrDefault<Tenant>()!;
            return ReturnObject<Group>.Found(linkGroupDetails,
                $"Group with id {id} retrieved successfully.");
        }
        catch (Exception e)
        {
            groupLogger.LogError(e.Message);
            return ReturnObject<Group>.NotFound("Error retrieving Group: " + e.Message);
        }
    }

    public async Task<List<Group>> GetAsync()
    {
        var tenantId = tenantContext.TenantId;
        var query = "SELECT g.GroupId, g.Name, g.Description, g.DateCreated, g.IsPublic,g.TenantId, " +
                    "u.UserId, u.FullName, u.Email, u.Phrase, u.DateCreated, " +
                    "L.LinkItemId, L.Name, L.Description, L.SourceLink, " +
                    "L.LastUpdated, L.GroupId, L.DateCreated," +
                    "T.Tenantid, T.Name, T.Description " +
                    "FROM Groups g " +
                    "JOIN Users u ON g.UserId = u.UserId " +
                    "LEFT JOIN LinkItems L on g.GroupId = L.GroupId " +
                    "JOIN Tenants T on g.TenantId = T.TenantId " +
                    "WHERE g.TenantId = @tenantId " +
                    "ORDER BY g.DateCreated DESC, g.Name ASC";
        try
        {
            groupLogger.LogInformation("Getting all Groups from database.");
            var grid = await currentDbConnection.QueryMultipleAsync(query, new { tenantId });
            var lookup = new Dictionary<string, Group>();
            grid.Read<Group, PhraseUser, LinkItem, Tenant, Group>((group, user, linkItem, tenant) =>
            {
                group.User = user;
                group.Tenant = tenant;
                if (!lookup.TryGetValue(group.GroupId, out _))
                    lookup.Add(group.GroupId, group);
                if (linkItem == null) return group;
                lookup[group.GroupId].LinkItems.Add(linkItem);

                return group;
            }, splitOn: "UserId,LinkItemId, TenantId");
            groupLogger.LogInformation("Found {GroupCount} groups .", lookup.Values.Count);
            return lookup.Values.ToList();
        }
        catch (Exception e)
        {
            groupLogger.LogError(e.Message);
            return new List<Group>();
        }
    }

    public async Task<List<Group>> SearchAsync(string searchTerm)
    {
        groupLogger.LogInformation("Searching Groups from database with term {SearchTerm}.", searchTerm);
        var tenantId = tenantContext.TenantId;
        var query = "SELECT g.GroupId, g.Name, g.Description, g.DateCreated, g.IsPublic, " +
                    "u.UserId, u.FullName, u.Email, u.Phrase, u.DateCreated, " +
                    "L.LinkItemId, L.Name, L.Description, L.SourceLink, " +
                    "L.LastUpdated, L.GroupId, L.DateCreated " +
                    "FROM Groups g " +
                    "JOIN Users u ON g.UserId = u.UserId " +
                    "LEFT JOIN LinkItems L on g.GroupId = L.GroupId " +
                    "JOIN Tenants T on g.TenantId = T.TenantId ";
        try
        {
            SqlMapper.GridReader grid;
            if (string.IsNullOrEmpty(query))
            {
                query += "WHERE g.TenantId = @tenantId ";
                query += "ORDER BY g.DateCreated DESC, g.Name ASC";
                grid = await currentDbConnection.QueryMultipleAsync(query, new { tenantId });
            }
            else
            {
                query += "WHERE g.Name LIKE @searchTerm OR g.Description LIKE @searchTerm " +
                         "OR L.Name LIKE @searchTerm OR L.Description LIKE @searchTerm " +
                         "AND g.TenantId = @tenantId " +
                         "ORDER BY g.DateCreated DESC, g.Name ASC";
                grid = await currentDbConnection.QueryMultipleAsync(query,
                    new { searchTerm = $"%{searchTerm}%", tenantId });
            }

            var lookup = new Dictionary<string, Group>();
            grid.Read<Group, PhraseUser, LinkItem, Tenant, Group>((group, user, linkItem, tenant) =>
            {
                group.User = user;
                group.Tenant = tenant;
                if (!lookup.TryGetValue(group.GroupId, out _))
                    lookup.Add(group.GroupId, group);
                if (linkItem == null) return group;
                lookup[group.GroupId].LinkItems.Add(linkItem);

                return group;
            }, splitOn: "UserId,LinkItemId, TenantId");
            groupLogger.LogInformation("Found {GroupCount} groups matching search term {SearchTerm} for {TenantId}.",
                lookup.Values.Count, searchTerm, tenantId);
            return lookup.Values.ToList();
        }
        catch (Exception e)
        {
            groupLogger.LogError(e.Message);
            return new List<Group>();
        }
    }

    public async Task<ReturnObject<List<Group>>> GetForUserAsync(string userId)
    {
        var tenant = tenantContext.TenantId;
        groupLogger.LogInformation("Retrieving all Groups from database for user {UserId}.", userId);
        var query = "SELECT g.GroupId, g.Name, g.Description, g.DateCreated, g.IsPublic, " +
                    "u.UserId, u.FullName, u.Email, u.Phrase, u.DateCreated, " +
                    "L.LinkItemId, L.Name, L.Description, L.SourceLink, " +
                    "L.LastUpdated, L.GroupId, L.DateCreated " +
                    "FROM Groups g " +
                    "JOIN Users u ON g.UserId = u.UserId " +
                    "LEFT JOIN LinkItems L on g.GroupId = L.GroupId " +
                    "JOIN Tenants T on g.TenantId = T.TenantId " +
                    "WHERE u.UserId = @userId AND g.TenantId = @tenant";
        try
        {
            var grid = await currentDbConnection.QueryMultipleAsync(query, new { userId, tenant });
            var lookup = new Dictionary<string, Group>();
            grid.Read<Group, PhraseUser, LinkItem, Tenant, Group>((group, user, linkItem, tenantToBelong) =>
            {
                group.User = user;
                group.Tenant = tenantToBelong;
                if (!lookup.TryGetValue(group.GroupId, out _))
                    lookup.Add(group.GroupId, group);

                if (linkItem == null) return group;
                lookup[group.GroupId].LinkItems.Add(linkItem);

                return group;
            }, splitOn: "UserId,LinkItemId, TenantId");
            groupLogger.LogInformation("Retrieved {GroupCount} groups for user {UserId} for {TenantId}.",
                lookup.Values.Count,
                userId, tenant);
            var data = lookup.Values.ToList();
            return ReturnObject<List<Group>>.Found(data, " Groups for user retrieved successfully.");
        }
        catch (Exception e)
        {
            groupLogger.LogError(e.Message);
            return ReturnObject<List<Group>>.NotFound("Error retrieving Groups for user: " + e.Message);
        }
    }
}