namespace MTOA.LinkGenerator.User;

public interface IUserDataContext
{
    UserViewModel GetCurrentUser();
    string TenantId { get; }
    Task LogOutAsync();
}