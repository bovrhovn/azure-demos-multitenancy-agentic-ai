using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Entities;
using MTOA.Interfaces.Read;

namespace MTOA.Data.SQL.Read;

public class GroupReadRepository(IDbConnection currentDbConnection, ILogger groupLogger) : IGroupReadRepository
{
    public async Task<ReturnObject<Group>> GetAsync(string id)
    {
        groupLogger.LogInformation("Getting Group from database with id {SearchTerm}.", id);
        var query = "SELECT g.GroupId, g.Name, g.Description, g.DateCreated, g.IsPublic " +
                    "FROM Groups g WHERE g.GroupId = @id;" +
                    "SELECT p.UserId, p.FullName, p.Email, p.DateCreated " +
                    "FROM Users p JOIN Groups GG on GG.UserId=p.UserId " +
                    "WHERE GG.GroupId = @id;" +
                    "SELECT L.LinkItemId, L.Name, L.Description, L.SourceLink, " +
                    "L.LastUpdated, L.GroupId, L.DateCreated " +
                    "FROM LinkItems L JOIN Groups hh on hh.GroupId=L.GroupId " +
                    "WHERE hh.GroupId = @id;";
        try
        {
            var grid = await currentDbConnection.QueryMultipleAsync(query, new { id });
            var linkGroupDetails = grid.ReadFirstOrDefault<Group>()!;
            linkGroupDetails.User = grid.ReadFirstOrDefault<User>()!;
            linkGroupDetails.LinkItems = grid.Read<LinkItem>().ToList();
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
        var query = "SELECT g.GroupId, g.Name, g.Description, g.DateCreated, g.IsPublic, " +
                    "u.UserId, u.FullName, u.Email, u.Phrase, u.DateCreated, " +
                    "L.LinkItemId, L.Name, L.Description, L.SourceLink, " +
                    "L.LastUpdated, L.GroupId, L.DateCreated " +
                    "FROM Groups g " +
                    "JOIN Users u ON g.UserId = u.UserId " +
                    "LEFT JOIN LinkItems L on g.GroupId = L.GroupId "+
                    "ORDER BY g.DateCreated DESC, g.Name ASC";
        try
        {
            var grid = await currentDbConnection.QueryMultipleAsync(query);
            var lookup = new Dictionary<string, Group>();
            grid.Read<Group, PhraseUser, LinkItem, Group>((group, user, linkItem) =>
            {
                group.User = user;
                if (!lookup.TryGetValue(group.GroupId, out _))
                    lookup.Add(group.GroupId, group);
                if (linkItem == null) return group;
                lookup[group.GroupId].LinkItems.Add(linkItem);

                return group;
            }, splitOn: "UserId,LinkItemId");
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
        var query = "SELECT g.GroupId, g.Name, g.Description, g.DateCreated, g.IsPublic, " +
                    "u.UserId, u.FullName, u.Email, u.Phrase, u.DateCreated, " +
                    "L.LinkItemId, L.Name, L.Description, L.SourceLink, " +
                    "L.LastUpdated, L.GroupId, L.DateCreated " +
                    "FROM Groups g " +
                    "JOIN Users u ON g.UserId = u.UserId " +
                    "LEFT JOIN LinkItems L on g.GroupId = L.GroupId ";
        try
        {
            SqlMapper.GridReader grid;
            if (string.IsNullOrEmpty(query))
            {
                query += "ORDER BY g.DateCreated DESC, g.Name ASC";
                grid = await currentDbConnection.QueryMultipleAsync(query);
            }
            else
            {
                query += "WHERE g.Name LIKE @searchTerm OR g.Description LIKE @searchTerm " +
                         "OR L.Name LIKE @searchTerm OR L.Description LIKE @searchTerm " +
                         "ORDER BY g.DateCreated DESC, g.Name ASC";
                grid = await currentDbConnection.QueryMultipleAsync(query, new { searchTerm = $"%{searchTerm}%" });
            }

            var lookup = new Dictionary<string, Group>();
            grid.Read<Group, PhraseUser, LinkItem, Group>((group, user, linkItem) =>
            {
                group.User = user;
                if (!lookup.TryGetValue(group.GroupId, out _))
                    lookup.Add(group.GroupId, group);
                if (linkItem == null) return group;
                lookup[group.GroupId].LinkItems.Add(linkItem);

                return group;
            }, splitOn: "UserId,LinkItemId");
            groupLogger.LogInformation("Found {GroupCount} groups matching search term {SearchTerm}.",
                lookup.Values.Count, searchTerm);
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
        groupLogger.LogInformation("Retrieving all Groups from database for user {UserId}.", userId);
        var query = "SELECT g.GroupId, g.Name, g.Description, g.DateCreated, g.IsPublic, " +
                    "u.UserId, u.FullName, u.Email, u.Phrase, u.DateCreated, " +
                    "L.LinkItemId, L.Name, L.Description, L.SourceLink, " +
                    "L.LastUpdated, L.GroupId, L.DateCreated " +
                    "FROM Groups g " +
                    "JOIN Users u ON g.UserId = u.UserId " +
                    "LEFT JOIN LinkItems L on g.GroupId = L.GroupId " +
                    "WHERE u.UserId = @userId";
        try
        {
            var grid = await currentDbConnection.QueryMultipleAsync(query, new { userId });
            var lookup = new Dictionary<string, Group>();
            grid.Read<Group, PhraseUser, LinkItem, Group>((group, user, linkItem) =>
            {
                group.User = user;
                if (!lookup.TryGetValue(group.GroupId, out _))
                    lookup.Add(group.GroupId, group);

                if (linkItem == null) return group;
                lookup[group.GroupId].LinkItems.Add(linkItem);

                return group;
            }, splitOn: "UserId,LinkItemId");
            groupLogger.LogInformation("Retrieved {GroupCount} groups for user {UserId}.", lookup.Values.Count,
                userId);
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