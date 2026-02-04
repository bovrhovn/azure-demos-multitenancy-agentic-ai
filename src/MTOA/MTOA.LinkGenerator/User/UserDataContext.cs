using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using MTOA.Interfaces.General;
using MTOA.Shared.Options;

namespace MTOA.LinkGenerator.User;

public class UserDataContext(
    IHttpContextAccessor httpContextAccessor,
    ITenantContext tenantContext,
    IOptions<AzureWebAdOptions> tenantInformation) : IUserDataContext
{
    public UserViewModel GetCurrentUser()
    {
        var httpContextUser = httpContextAccessor.HttpContext?.User!;

        if (httpContextUser.Identity is { IsAuthenticated: false })
        {
            return new UserViewModel
            {
                UserId = "",
                Email = "",
                TenantId = ""
            };
        }

        var tenantId = tenantContext.TenantId;
        var currentUser = new UserViewModel
        {
            UserId = httpContextUser.FindFirst("name")!.Value,
            Email = httpContextUser.FindFirst("preferred_username")!.Value,
            TenantId = tenantId
        };
        //inquiry in database for ID and then save it to current user
        //for demos purposes we will just use the default value for now
        currentUser.UserId = "1";
        return currentUser;
    }

    public string TenantId => tenantContext.TenantId;

    public Task LogOutAsync() => httpContextAccessor.HttpContext?.SignOutAsync() ?? Task.CompletedTask;
}