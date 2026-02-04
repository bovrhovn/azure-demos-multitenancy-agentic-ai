using System.Collections.Immutable;
using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MTOA.Entities;
using MTOA.Interfaces.General;
using MTOA.Shared.General;

namespace MTOA.Data.SQL.General;

public class PhraseUserService(IDbConnection connection, ITenantContext tenantContext, ILogger logger) : IUserService
{
    public async Task<ReturnObject<User>> LoginWithEmailAsync(string email, string password)
    {
        logger.LogInformation("Attempting login for email: {Email}", email);
        try
        {
            var currentUser = await connection.QuerySingleOrDefaultAsync<PhraseUser>(
                "SELECT U.UserId, U.FullName, U.Email, U.Phrase, U.DateCreated FROM Users U WHERE U.Email=@username",
                new { username = email });

            if (currentUser == null)
            {
                logger.LogWarning("Login failed: user with email {Email} not found", email);
                return ReturnObject<User>.NotFound("Login failed: invalid username or password");
            }

            logger.LogInformation("User with email {Email} found, verifying password", email);
            if (PasswordHasher.VerifyPassword(currentUser.Phrase, password))
            {
                logger.LogInformation("Login successful for email: {Email}", email);
                var tenants = await connection
                    .QueryAsync<Tenant>("SELECT T.TenantId, T.Name, T.Description " +
                                        "FROM Tenants T " +
                                        "JOIN User2Tenants UT on UT.TenantId=T.TenantId " +
                                        "WHERE UT.UserId=@userId",
                        new { userId = currentUser.UserId });
                //check if existing in tenants
                var currentTenantId = tenantContext.TenantId;
                var singledInTenant = tenants.SingleOrDefault(currentTenant => currentTenantId == currentTenant.TenantId);
                if (singledInTenant == null)
                {
                    logger.LogWarning("User {UserId} does not belong to tenant {TenantId}", currentUser.UserId, currentTenantId);
                    return ReturnObject<User>.NotFound("Login failed: user does not belong to the current");
                }
                
                var phraseUser = new PhraseUser
                {
                    UserId = currentUser.UserId,
                    Email = currentUser.Email,
                    Phrase = "",
                    FullName = currentUser.FullName,
                    DateCreated = currentUser.DateCreated,
                    Tenants = tenants.ToImmutableList(),
                    SignedInTenant = singledInTenant
                };
                return ReturnObject<User>.Found(phraseUser);
            }

            logger.LogWarning("Login failed: invalid password for email {Email}", email);
            return ReturnObject<User>.NotFound("Login failed: invalid username or password");
        }
        catch (Exception e)
        {
            logger.LogError(e, "Login failed");
            return ReturnObject<User>.NotFound("Login failed: " + e.Message);
        }
    }
}