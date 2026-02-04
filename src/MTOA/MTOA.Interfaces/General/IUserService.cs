using MTOA.Entities;

namespace MTOA.Interfaces.General;

public interface IUserService
{
    Task<ReturnObject<User>> LoginWithEmailAsync(string email, string password);
}