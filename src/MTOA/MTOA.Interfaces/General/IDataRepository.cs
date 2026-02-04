using MTOA.Entities;

namespace MTOA.Interfaces.General;

public interface IDataRepository<T> : IReadRepository<T> where T : class
{
    //add
    Task<OperationStatus<T>> AddAsync(T groupOfLinks);
    //update
    Task<OperationStatus<T>> UpdateAsync(T linkGroup);
    //delete
    Task<OperationStatus<T>> DeleteAsync(string id);
}