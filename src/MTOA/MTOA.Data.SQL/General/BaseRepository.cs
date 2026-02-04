using System.Data;
using MTOA.Entities;
using MTOA.Interfaces.General;

namespace MTOA.Data.SQL.General;

public abstract class BaseRepository<TEntity>(IDbConnection connection, ITenantContext tenantContext) : IDataRepository<TEntity>
    where TEntity : class
{
    public required IDbConnection Connection { get; init; } = connection;
    public string TenantId => tenantContext.TenantId;
    public Task<ReturnObject<TEntity>> GetAsync(string id) =>
        Task.FromResult(ReturnObject<TEntity>.NotFound("Not implemented"));
    public virtual Task<List<TEntity>> GetAsync() => Task.FromResult(new List<TEntity>());
    public virtual Task<List<TEntity>> SearchAsync(string searchTerm) => Task.FromResult(new List<TEntity>());
    public virtual Task<OperationStatus<TEntity>> AddAsync(TEntity groupOfLinks) =>
        throw new NotImplementedException("Not implemented");
    public virtual Task<OperationStatus<TEntity>> UpdateAsync(TEntity linkGroup) => throw new NotImplementedException("Not implemented");
    public virtual Task<OperationStatus<TEntity>> DeleteAsync(string id) => throw new NotImplementedException("Not implemented");
}