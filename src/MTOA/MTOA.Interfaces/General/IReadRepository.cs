using MTOA.Entities;

namespace MTOA.Interfaces.General;

public interface IReadRepository<T> where T : class
{
    //get
    Task<ReturnObject<T>> GetAsync(string id);
    Task<List<T>> GetAsync();
    Task<List<T>> SearchAsync(string searchTerm);
}