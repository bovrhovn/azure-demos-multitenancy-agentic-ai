using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Entities;
using MTOA.Interfaces.General;

namespace MTOA.Data.SQL.General;

public class SettingsService(IDbConnection connection, ITenantContext tenantContext, ILogger logger) : ISettingsService
{
    public async Task<OperationStatus<AppSettings>> UpdateAsync(AppSettings settings)
    {
        logger.LogInformation("Updating app settings or inserting.");
        try
        {
            var tenantId = settings.User.SignedInTenant.TenantId;
            var userSettings = await connection.QuerySingleOrDefaultAsync<AppSettings>(
                "SELECT S.SettingsId as AppSettingsId FROM Settings S " +
                "WHERE S.UserId = @userId AND S.TenantId = @tenantId",
                new { userId = settings.User.UserId, tenantId });
            if (userSettings == null)
            {
                logger.LogInformation("No existing settings found. Inserting new settings for user {UserId}.",
                    settings.User.UserId);
                var insertQuery = @"
                    INSERT INTO Settings (FromEmail, UserId, TenantId, Deployment)
                    VALUES (@FromEmail, @UserId, @tenantId,@depl);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                var newSettingsId = await connection.QuerySingleAsync<int>(insertQuery, new
                {
                    settings.FromEmail,
                    settings.User.UserId,
                    tenantId,
                    depl = settings.Deployment
                });
                settings.AppSettingsId = newSettingsId.ToString();
                logger.LogInformation("New settings inserted with SettingsId {SettingsId}.", newSettingsId);
                return OperationStatus<AppSettings>.Succeeded(settings, "Settings inserted successfully.");
            }

            logger.LogInformation("Existing settings found. Updating settings for user {UserId}.",
                settings.User.UserId);
            var updateQuery = @"
                    UPDATE Settings
                    SET FromEmail = @FromEmail
                    WHERE UserId = @UserId
                    AND TenantId = @tenantId;";
            await connection.ExecuteAsync(updateQuery, new
            {
                settings.FromEmail,
                settings.User.UserId,
                tenantId
            });
            logger.LogInformation("Settings updated for user {UserId}.", settings.User.UserId);
            return OperationStatus<AppSettings>.Succeeded(settings, "Settings updated successfully.");
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return OperationStatus<AppSettings>.Failed(settings, "Error updating user settings: " + e.Message);
        }
    }

    public async Task<ReturnObject<AppSettings>> GetAsync(string userId)
    {
        var tenantId = tenantContext.TenantId;
        logger.LogInformation("Retrieving app settings for user {UserId} for specific {TenantId}.",
            userId, tenantId);
        try
        {
            var userSettings = await connection.QuerySingleOrDefaultAsync<AppSettings>(
                "SELECT S.SettingsId as AppSettingsId, S.FromEmail, S.UserId, U.FullName, U.Email, U.DateCreated, U.Deployment  FROM Settings S " +
                "JOIN Users U on U.UserId = S.UserId " +
                "WHERE S.UserId = @UserId AND S.TenantId = @tenantId",
                new { UserId = userId, tenantId = tenantId });
            if (userSettings == null)
            {
                logger.LogWarning("User {UserId} not found.", userId);
                return ReturnObject<AppSettings>.NotFound("User settings not found.");
            }

            logger.LogInformation("App settings found for user {UserId}.", userId);
            return ReturnObject<AppSettings>.Found(userSettings);
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return ReturnObject<AppSettings>.NotFound("Error retrieving user settings: " + e.Message);
        }
    }

    public async Task<ReturnObject<List<AppSettings>>> GetForTenantAsync(string tenantId = "")
    {
        if (string.IsNullOrEmpty(tenantId))
            tenantId = tenantContext.TenantId;
        logger.LogInformation("Retrieving app settings for specific {TenantId}.",
            tenantId);
        try
        {
            var userSettings = await connection.QueryAsync<AppSettings>(
                "SELECT S.SettingsId as AppSettingsId, S.FromEmail, S.UserId, U.FullName, U.Email, U.DateCreated, U.Deployment  FROM Settings S " +
                "JOIN Users U on U.UserId = S.UserId " +
                "WHERE S.TenantId = @tenantId",
                new { tenantId });

            if (userSettings.Any())
            {
                logger.LogInformation("App settings found for tenant {TenantId}.", tenantId);
                return ReturnObject<List<AppSettings>>.Found(userSettings.ToList(), " Settings found for tenant.");
            }
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return ReturnObject<List<AppSettings>>.NotFound("User settings not found. Error: " + e.Message);
        }
        return ReturnObject<List<AppSettings>>.NotFound("User settings not found.");
    }
}