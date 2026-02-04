using MTOA.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<ILogger>(p =>
{
    var loggerFactory = p.GetRequiredService<ILoggerFactory>();
    return loggerFactory.CreateLogger("tenant-picker");
});
builder.AddServiceDefaults();
builder.AddDataServicesDefault();
builder.Services.AddRazorPages();

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();