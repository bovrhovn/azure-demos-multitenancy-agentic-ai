using MTOA.Entities;

namespace MTOA.Interfaces.General;

public interface ISettingsService
{
    Task<OperationStatus<AppSettings>> UpdateAsync(AppSettings settings);
    Task<ReturnObject<AppSettings>> GetAsync(string userId);
    Task<ReturnObject<List<AppSettings>>> GetForTenantAsync(string tenantId = "");
}