using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Entities;
using MTOA.Interfaces.Read;

namespace MTOA.Data.SQL.Read;

public class CategoryReadRepository(IDbConnection connection, ILogger logger) : ICategoryReadRepository
{
    public async Task<ReturnObject<Category>> GetAsync(string id)
    {
        logger.LogInformation("Getting category with ID: {Id}", id);
        var category = ReturnObject<Category>.NotFound();
        var query = "SELECT CategoryId, Name FROM Categories WHERE Id = @categoryId";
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
        logger.LogInformation("Getting categories from database");
        var query = "SELECT CategoryId, Name FROM Categories";
        var list = new List<Category>();
        try
        {
            var data = await connection.QueryAsync<Category>(query);
            list = data.ToList();
            logger.LogInformation("Retrieved {Count} categories from database", list.Count);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error occurred while retrieving categories from database");
        }

        return list;
    }

    public async Task<List<Category>> SearchAsync(string searchTerm)
    {
        logger.LogInformation("Searching categories with term: {SearchTerm}", searchTerm);
        if (string.IsNullOrEmpty(searchTerm))
        {
            logger.LogInformation("Getting back all categories as search term is empty");
            return await GetAsync();
        }
        var query = "SELECT CategoryId, Name FROM Categories WHERE Name LIKE '%@searchTerm%'";
        var list = new List<Category>();
        try
        {
            var data = await connection.QueryAsync<Category>(query);
            list = data.ToList();
            logger.LogInformation("Retrieved {Count} categories from database", list.Count);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error occurred while retrieving categories from database");
        }

        return list;
    }
}