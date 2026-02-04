using Microsoft.AspNetCore.Http;
using MTOA.Interfaces.General;

namespace MTOA.Shared.Tenant;

public sealed class TenantContext(IHttpContextAccessor accessor) : ITenantContext
{
    public string TenantId
    {
        get
        {
            var defaultTenantId = "1";
            var ctx = accessor.HttpContext;
            if (ctx is null) return defaultTenantId;

            return (ctx.Items.TryGetValue(TenantContextMiddleware.TenantIdItemKey, out var v)
                ? v.ToString()
                : "") ?? defaultTenantId;
        }
    }
}
