using MTOA.Entities;
using MTOA.Interfaces.General;

namespace MTOA.Interfaces.Read;

public interface IGroupReadRepository : IReadRepository<Group>
{
    Task<ReturnObject<List<Group>>> GetForUserAsync(string userId);
}