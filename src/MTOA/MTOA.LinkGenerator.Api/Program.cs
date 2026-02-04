using System.Net;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Identity.Web;
using MTOA.Data.AI;
using MTOA.Interfaces.Generation;
using MTOA.LinkGenerator.Api.ApiAuth;
using MTOA.LinkGenerator.Api.Apis.General;
using MTOA.LinkGenerator.Api.Apis.Generation;
using MTOA.LinkGenerator.Api.Apis.Groups;
using MTOA.LinkGenerator.Api.Apis.Recommendations;
using MTOA.LinkGenerator.Api.Apis.Search;
using MTOA.ServiceDefaults;
using MTOA.Shared.General;
using MTOA.Shared.Options;
using MTOA.Shared.Routes;
using MTOA.Shared.Tenant;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(settings => settings.AddServerHeader = false);
var loggerFactory = LoggerFactory.Create(loggingBuilder =>
{
    loggingBuilder.AddConsole();
    loggingBuilder.AddDebug();
});
builder.Services.AddTransient<ILogger>(_ => loggerFactory.CreateLogger("backend"));
//system defaults
builder.AddServiceDefaults();
builder.AddOptionsDefault();
//common data services for both frontend and backend
builder.AddDataServicesDefault();
builder.AddCorsDefault();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(
        builder.Configuration.GetSection(AzureRestAdOptions.RestSectionName));

//AI client configuration
builder.AddAzureChatCompletionsClient("MtoaAI")
    .AddChatClient();
builder.Services.AddScoped<IRecommendationService, DataRecommendationService>();
builder.Services.AddScoped<ILinkGenerationService, LinkGenerationService>();
builder.Services.AddSingleton<ApiKeyEndpointFilter>();

var requireAuthPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();

builder.Services.AddAuthorizationBuilder().SetFallbackPolicy(requireAuthPolicy);

// build the app
var app = builder.Build();

app.MapDefaultEndpoints();
app.UseRouting();
app.UseCors(GeneralStrings.CorsPolicyFrontEnd);
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TenantContextMiddleware>();
app.UseExceptionHandler(options =>
{
    options.Run(async context =>
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "application/json";
        var exception = context.Features.Get<IExceptionHandlerFeature>();
        if (exception != null)
        {
            var message = $"{exception.Error.Message}";
            await context.Response.WriteAsync(message).ConfigureAwait(false);
        }
    });
});
// endpoint mappings
app.MapGroup(ApiRouteNames.AIBaseRoute)
    .MapDataRecommendationApis();
//.AddEndpointFilter<ApiKeyEndpointFilter>();
app.MapGroup(ApiRouteNames.GenerationBaseRoute)
    .MapLinkGenerationApis();
app.MapGroup(ApiRouteNames.GeneralBaseRoute)
    .MapGeneralApis();
app.MapGroup(ApiRouteNames.GroupBaseRoute)
    .MapGroupApis();
app.MapGroup(ApiRouteNames.SearchBaseRoute)
    .MapSearchApi();

//run the app with settings
app.Run();