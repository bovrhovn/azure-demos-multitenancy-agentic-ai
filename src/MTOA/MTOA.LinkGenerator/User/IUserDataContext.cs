namespace MTOA.LinkGenerator.User;

public interface IUserDataContext
{
    UserViewModel GetCurrentUser();
    Task LogOutAsync();
}