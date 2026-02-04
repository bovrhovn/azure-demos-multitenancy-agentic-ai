using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Entities;
using MTOA.Interfaces.General;
using MTOA.Interfaces.Read;

namespace MTOA.Data.SQL.Read;

public class CategoryReadRepository(IDbConnection connection, ITenantContext context, ILogger logger)
    : ICategoryReadRepository
{
    public async Task<ReturnObject<Category>> GetAsync(string id)
    {
        logger.LogInformation("Getting category with ID: {Id}", id);
        var category = ReturnObject<Category>.NotFound();
        var query = "SELECT CategoryId, Name FROM Categories WHERE CategoryId = @categoryId";
        try
        {
            var categoryResult = await connection.QuerySingleOrDefaultAsync<Category>(query, new { categoryId = id });
            if (categoryResult != null)
            {
                category = ReturnObject<Category>.Found(categoryResult);
                logger.LogInformation("Category found with ID: {Id}", id);
                return category;
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error occurred while retrieving category with ID: {Id}", id);
        }

        return category;
    }

    public async Task<List<Category>> GetAsync()
    {
        var tenantId = context.TenantId;
        logger.LogInformation("Getting categories from database for tenant: {TenantId}", tenantId);
        var query = "SELECT C.CategoryId, C.Name, C.TenantId, " +
                    "D.TenantId, D.Name, D.Description " +
                    "FROM Categories C " +
                    "JOIN Tenants D ON C.TenantId = D.TenantId " +
                    "WHERE C.TenantId=@tenantId;";
        var list = new List<Category>();
        try
        {
            var grid = await connection.QueryMultipleAsync(query, new { tenantId });
            var lookup = new Dictionary<string, Category>();
            grid.Read<Category, Tenant, Category>((category, tenant) =>
            {
                category.Tenant = tenant;
                if (!lookup.TryGetValue(category.CategoryId, out _))
                    lookup.Add(category.CategoryId, category);
                return category;
            }, splitOn: "CategoryId,TenantId");
            logger.LogInformation("Retrieved {Count} categories from database", list.Count);
            list = lookup.Values.ToList();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error occurred while retrieving categories from database");
        }

        return list;
    }

    public async Task<List<Category>> SearchAsync(string searchTerm)
    {
        var tenantId = context.TenantId;
        logger.LogInformation("Searching categories with term: {SearchTerm} and {TenantId}", searchTerm, tenantId);
        if (string.IsNullOrEmpty(searchTerm))
        {
            logger.LogInformation("Getting back all categories as search term is empty");
            return await GetAsync();
        }

        var query = "SELECT C.CategoryId, C.Name, C.TenantId, " +
                    "D.TenantId, D.Name, D.Description " +
                    "FROM Categories C " +
                    "JOIN Tenants D ON C.TenantId = D.TenantId " +
                    "WHERE C.TenantId=@tenantId AND C.Name LIKE @searchTerm";
        var list = new List<Category>();
        try
        {
            var grid = await connection.QueryMultipleAsync(query, new { tenantId, searchTerm = $"%{searchTerm}%" });
            var lookup = new Dictionary<string, Category>();
            grid.Read<Category, Tenant, Category>((category, tenant) =>
            {
                category.Tenant = tenant;
                if (!lookup.TryGetValue(category.CategoryId, out _))
                    lookup.Add(category.CategoryId, category);
                return category;
            }, splitOn: "CategoryId,TenantId");
            logger.LogInformation("Retrieved {Count} categories from database based on search", list.Count);
            list = lookup.Values.ToList();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error occurred while retrieving categories from database");
        }

        return list;
    }
}