using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MTOA.Interfaces.General;
using MTOA.Interfaces.Read;
using MTOA.LinkGenerator.Helpers;
using MTOA.LinkGenerator.User;

namespace MTOA.LinkGenerator.Pages.Profile;

[AllowAnonymous]
public class LoginPageModel(ILogger<LoginPageModel> logger, IUserService userService, 
    ITenantReadRepository tenantReadRepository) : PageModel
{
    public void OnGet() => logger.LogInformation("LoginPageModel OnGet called at {Time}", DateTime.UtcNow);

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrEmpty(LoginModel.Email) || string.IsNullOrEmpty(LoginModel.Password))
        {
            logger.LogWarning("Invalid login model - email or password is empty");
            TempData[StringHelper.MessageInfo] = "Invalid login attempt - check if username and password are not empty.";
            return Page();
        }

        logger.LogInformation("Login attempt for {Email}", LoginModel.Email);
        var loginStatus = await userService.LoginWithEmailAsync(LoginModel.Email, LoginModel.Password);
        if (loginStatus.HasBeenFound)
        {
            logger.LogInformation("User {Email} logged in successfully", LoginModel.Email);
            await HttpContext.SignInAsync(loginStatus.Data!.GenerateClaims(LoginModel.TenantId));
        }
        else
        {
            logger.LogWarning("Login failed for {Email}: {ErrorMessage}", LoginModel.Email, loginStatus.Message);
            TempData[StringHelper.MessageInfo] = loginStatus.Message;
            return Page();
        }

        if (string.IsNullOrEmpty(ReturnUrl)) return RedirectToPage("/Starter/Index", new { tenantId = LoginModel.TenantId });

        logger.LogInformation("Redirecting to {RedirectUrl}", ReturnUrl);
        return Redirect(ReturnUrl);
    }

    public async Task<IActionResult> OnGetTenants()
    {
        logger.LogInformation("Fetching all tenants from database");
        var tenants = await tenantReadRepository.GetAsync();
        return new JsonResult(tenants);
    }
    
    [BindProperty(SupportsGet = true)] public string ReturnUrl { get; set; } = string.Empty;
    [BindProperty] public required LoginViewModel LoginModel { get; set; }
}