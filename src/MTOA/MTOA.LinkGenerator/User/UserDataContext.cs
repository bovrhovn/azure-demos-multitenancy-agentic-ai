using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace MTOA.LinkGenerator.User;

public class UserDataContext(IHttpContextAccessor httpContextAccessor) : IUserDataContext
{
    public UserViewModel GetCurrentUser()
    {
        var httpContextUser = httpContextAccessor.HttpContext?.User!;

        if (httpContextUser.Identity is { IsAuthenticated: false })
        {
            return new UserViewModel
            {
                UserId = "",
                Email = ""
            };
        }
        
        var currentUser = new UserViewModel
        {
            UserId = httpContextUser.FindFirst(ClaimTypes.NameIdentifier)!.Value,
            Email = httpContextUser.FindFirst(ClaimTypes.Email)!.Value
        };
        return currentUser;
    }

    public Task LogOutAsync() => httpContextAccessor.HttpContext?.SignOutAsync() ?? Task.CompletedTask;
}