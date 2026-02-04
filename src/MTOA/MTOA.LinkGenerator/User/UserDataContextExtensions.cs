using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace MTOA.LinkGenerator.User;

public static class UserDataContextExtensions
{
    extension(Entities.User user)
    {
        public ClaimsPrincipal GenerateClaims(string tenantId)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.UserData, tenantId)
            };
            return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        }
    }
}