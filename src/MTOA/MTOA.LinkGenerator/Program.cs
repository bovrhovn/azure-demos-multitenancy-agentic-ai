using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using MTOA.LinkGenerator.User;
using MTOA.ServiceDefaults;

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
builder.Services.AddRazorPages().AddRazorPagesOptions(options =>
    options.Conventions.AddPageRoute("/Starter/Index", ""));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = new PathString("/Profile/Login"));

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();