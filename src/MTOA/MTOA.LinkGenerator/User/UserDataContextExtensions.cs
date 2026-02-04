using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace MTOA.LinkGenerator.User;

public static class UserDataContextExtensions
{
    extension(Entities.User user)
    {
        public ClaimsPrincipal GenerateClaims()
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId),
                new(ClaimTypes.Email, user.Email)
            };
            return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        }
    }
}