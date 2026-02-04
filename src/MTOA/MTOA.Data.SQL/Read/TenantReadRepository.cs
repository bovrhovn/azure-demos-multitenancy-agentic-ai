using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Entities;
using MTOA.Interfaces.Read;

namespace MTOA.Data.SQL.Read;

public class TenantReadRepository(IDbConnection connection, ILogger logger) : ITenantReadRepository
{
    public async Task<ReturnObject<Tenant>> GetAsync(string id)
    {
        logger.LogInformation("Get called at {Time} for Id {Id}", DateTime.UtcNow, id);
        var tenant = ReturnObject<Tenant>.NotFound();
        var query = "SELECT TenantId, Name, Description FROM Tenants WHERE TenantId = @tenantId";
        try
        {
            var tenantResult = await connection.QuerySingleOrDefaultAsync<Tenant>(query, new { tenantId = id });
            if (tenantResult != null)
            {
                tenant = ReturnObject<Tenant>.Found(tenantResult);
                logger.LogInformation("Tenant found with ID: {Id}", id);
                return tenant;
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error occurred while retrieving tenant with ID: {Id}", id);
        }

        return tenant;
    }

    public async Task<List<Tenant>> GetAsync()
    {
        logger.LogInformation("Get all tenants called at {Time} ", DateTime.UtcNow);
        var query = "SELECT TenantId, Name, Description FROM Tenants";
        try
        {
            var tenants = await connection.QueryAsync<Tenant>(query);
            logger.LogInformation("Retrieved {Count} tenants from database", tenants.Count());
            return tenants.ToList();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error occurred while retrieving tenants");
        }

        return [];
    }

    public async Task<List<Tenant>> SearchAsync(string searchTerm)
    {
        logger.LogInformation("Get all tenants called at {Time} ", DateTime.UtcNow);
        if (string.IsNullOrEmpty(searchTerm))
        {
            logger.LogInformation("Search Term is empty, returning all tenants");
            return await GetAsync();
        }
        var query = "SELECT TenantId, Name, Description FROM Tenants " +
                    "WHERE Name LIKE @searchTerm OR Description LIKE @searchTerm";
        try
        {
            var tenants = await connection.QueryAsync<Tenant>(query, new { searchTerm = $"%{searchTerm}%" });
            logger.LogInformation("Retrieved {Count} tenants from database", tenants.Count());
            return tenants.ToList();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error occurred while retrieving tenants");
        }

        return [];
    }
}