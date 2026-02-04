using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Entities;
using MTOA.Interfaces.General;

namespace MTOA.Data.SQL.General;

public class SettingsService(IDbConnection connection, ILogger logger) : ISettingsService
{
    public async Task<OperationStatus<AppSettings>> UpdateAsync(AppSettings settings)
    {
        logger.LogInformation("Updating app settings or inserting.");
        try
        {
            var userSettings = await connection.QuerySingleOrDefaultAsync<AppSettings>(
                "SELECT S.SettingsId as AppSettingsId FROM Settings S WHERE S.UserId = @currentSettingsId",
                new { currentSettingsId = settings.User.UserId });
            if (userSettings == null)
            {
                logger.LogInformation("No existing settings found. Inserting new settings for user {UserId}.", 
                    settings.User.UserId);
                var insertQuery = @"
                    INSERT INTO Settings (FromEmail, UserId)
                    VALUES (@FromEmail, @UserId);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                var newSettingsId = await connection.QuerySingleAsync<int>(insertQuery, new
                {
                    settings.FromEmail,
                    settings.User.UserId
                });
                settings.AppSettingsId = newSettingsId.ToString();
                logger.LogInformation("New settings inserted with SettingsId {SettingsId}.", newSettingsId);
                return OperationStatus<AppSettings>.Succeeded(settings, "Settings inserted successfully.");
            }

            logger.LogInformation("Existing settings found. Updating settings for user {UserId}.", settings.User.UserId);
            var updateQuery = @"
                    UPDATE Settings
                    SET FromEmail = @FromEmail
                    WHERE UserId = @UserId";
            await connection.ExecuteAsync(updateQuery, new
            {
                settings.FromEmail,
                settings.User.UserId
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
        logger.LogInformation("Retrieving app settings for user {UserId}.", userId);
        try
        {
            var userSettings = await connection.QuerySingleOrDefaultAsync<AppSettings>(
                "SELECT S.SettingsId as AppSettingsId, S.FromEmail, S.UserId, U.FullName, U.Email, U.DateCreated  FROM Settings S " +
                "JOIN Users U on U.UserId = S.UserId "+
                "WHERE S.UserId = @UserId",
                new { UserId = userId });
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
}