using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using MTOA.LinkGenerator.User;
using MTOA.ServiceDefaults;
using MTOA.Shared.General;
using MTOA.Shared.Options;
using MTOA.Shared.Tenant;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(settings => settings.AddServerHeader = false);
builder.Services.AddTransient<ILogger>(p =>
{
    var loggerFactory = p.GetRequiredService<ILoggerFactory>();
    return loggerFactory.CreateLogger("frontend");
});
builder.AddServiceDefaults();
builder.AddOptionsDefault();
//common data services for both frontend and backend
builder.AddDataServicesDefault();
//frontend specific data services
builder.AddDataServicesForFrontend();
//local services
builder.Services.AddScoped<IUserDataContext, UserDataContext>();
builder.Services.AddSingleton<ITempDataProvider, CookieTempDataProvider>();
//builder.Services.AddMemoryCache();
builder.Services
    .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(
        builder.Configuration.GetSection(AzureWebAdOptions.WebSectionName))
    .EnableTokenAcquisitionToCallDownstreamApi()
    .AddDownstreamApi(GeneralStrings.DownStreamAPIName,
        builder.Configuration.GetSection(AzureWebRestApi.SectionName))
    .AddInMemoryTokenCaches(); //in production, replace with a distributed cache

builder.Services.Configure<CookieAuthenticationOptions>(
    CookieAuthenticationDefaults.AuthenticationScheme,
    options =>
    {
        options.Events.OnValidatePrincipal = async context =>
        {
            var user = context.Principal;
            if (user == null || user.Identity?.IsAuthenticated != true)
                return;
            var services = context.HttpContext.RequestServices;
            var tokenAcquisition = context.HttpContext.RequestServices
                .GetRequiredService<ITokenAcquisition>();

            var downstreamApiOptions =
                services.GetRequiredService<IOptions<AzureWebRestApi>>().Value;

            try
            {
                // Just checking presence in cache; token value not needed.
                _ = await tokenAcquisition.GetAccessTokenForUserAsync(
                    downstreamApiOptions.Scopes,
                    authenticationScheme: OpenIdConnectDefaults.AuthenticationScheme,
                    user: user);
            }
            catch (MicrosoftIdentityWebChallengeUserException ex)
                when (AccountDoesNotExistInTokenCache(ex))
            {
                context.RejectPrincipal();
            }
        };
    });

static bool AccountDoesNotExistInTokenCache(MicrosoftIdentityWebChallengeUserException ex)
{
    // Microsoft docs use inner exception inspection to detect "user_null"
    if (ex.InnerException is MsalUiRequiredException msalEx)
    {
        // "user_null" => MSAL couldn't resolve an account from cache
        return string.Equals(msalEx.ErrorCode, "user_null", StringComparison.OrdinalIgnoreCase);
    }

    return false;
}

builder.Services.AddRazorPages()
    .AddRazorPagesOptions(options =>
        options.Conventions.AddPageRoute("/Starter/Index", ""))
    .AddMicrosoftIdentityUI();

var requireAuthPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();

builder.Services.AddAuthorizationBuilder().SetFallbackPolicy(requireAuthPolicy);

var app = builder.Build();
app.MapDefaultEndpoints();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TenantContextMiddleware>();
app.MapRazorPages();
app.Run();