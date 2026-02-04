using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;
using MTOA.Shared.General;

namespace MTOA.Shared.Tenant;

public sealed class TenantContextMiddleware : IMiddleware
{
    public const string TenantIdItemKey = "TenantId";

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        // exclude health from tenant context processing
        if (context.Request.Path.StartsWithSegments(GeneralStrings.HealthEndpointPath,
                StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        // 1) Resolve tenant id from preferred sources
        var tenantId = string.Empty;
        //if authenticated, use the user identity's tenant id
        if (context.User.Identity is { IsAuthenticated: true })
        {
            var tenantClaimType = "http://schemas.microsoft.com/identity/claims/tenantid";
            var userTenantId = context.User.FindFirst(tenantClaimType)?.Value;
            
            // GET tenant data and set in context items the right one
            if (!string.IsNullOrEmpty(userTenantId))
                tenantId = "1"; //retrieve from cache or database or other source
        }
        
        if (string.IsNullOrEmpty(tenantId))
            tenantId = GetFromQuery(context) ??
                       GetFromHeader(context) ??
                       GetFromJwtClaim(context);

        if (string.IsNullOrWhiteSpace(tenantId))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Missing tenant id");
            return;
        }

        context.Items[TenantIdItemKey] = tenantId;
        await next(context);
    }

    private static string? GetFromQuery(HttpContext ctx)
        => ctx.Request.Query.TryGetValue(GeneralStrings.TenantIdQuery, out var v) ? v.ToString() : null;

    private static string? GetFromHeader(HttpContext ctx)
        => ctx.Request.Headers.TryGetValue(GeneralStrings.TenantIdHeader, out var v) ? v.ToString() : null;

    private static string? GetFromJwtClaim(HttpContext ctx)
    {
        // If you use authentication, context.User may already be populated after UseAuthentication()
        var claim = ctx.User?.FindFirst(ClaimTypes.UserData)?.Value;
        if (!string.IsNullOrWhiteSpace(claim))
            return claim;

        // Fallback: parse Authorization header manually (optional)
        var auth = ctx.Request.Headers[HeaderNames.Authorization].ToString();

        if (!AuthenticationHeaderValue.TryParse(auth, out var headerValue))
        {
            // Header exists but is malformed
            return claim;
        }

        var hasBearer =
            headerValue.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(headerValue.Parameter);

        if (!hasBearer) return string.Empty;

        var token = headerValue.Parameter; // the JWT/access token string
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        return jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.UserData)?.Value;
    }
}