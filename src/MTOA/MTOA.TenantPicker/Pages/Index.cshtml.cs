using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.Entities;
using MTOA.Interfaces.Read;

namespace MTOA.TenantPicker.Pages;

public class IndexPageModel(ILogger<IndexPageModel> logger, ITenantReadRepository tenantReadRepository) : PageModel
{
    public async Task OnGet()
    {
        logger.LogInformation("Index page accessed at {Time}", DateTime.UtcNow);
        var tenants = await tenantReadRepository.GetAsync();
        Tenants = tenants.ToList();
        logger.LogInformation("Retrieved {Count} tenants from repository", Tenants.Count);
    }

    [BindProperty]
    public required List<Tenant> Tenants { get; set; }
}