var builder = DistributedApplication.CreateBuilder(args);

//configure database connections with already DB and use created connection strings in appsettings.json
var appdb = builder.AddConnectionString("MtoaDb", "Data__ConnectionString");
//add existing foundry resource connection string
var foundryResource = builder.AddConnectionString("MtoaAI", "MtoaAI__ConnectionString");
//workloads
var linkGeneratorApi = builder.AddProject<Projects.MTOA_LinkGenerator_Api>("linkgenerator-api",
        launchProfileName: null)
    .WithHttpsEndpoint(name: "rest-api", port: 54433, isProxied: false)
    .WithUrlForEndpoint("rest-api", settings =>
    {
        settings.DisplayText = "Link Generator API";
        settings.DisplayLocation = UrlDisplayLocation.SummaryAndDetails;
    })
    .WithHttpHealthCheck("/health", endpointName: "rest-api")
    .WithReference(appdb)
    .WithReference(foundryResource);
var webUI = builder.AddProject<Projects.MTOA_LinkGenerator>("linkgenerator-web", launchProfileName: null)
    .WithHttpsEndpoint(name: "webui", port: 7266, isProxied: false)
    .WithHttpHealthCheck("/health", endpointName: "webui")
    .WithUrlForEndpoint("webui", settings =>
    {
        settings.DisplayText = "Link Generator Web UI";
        settings.DisplayLocation = UrlDisplayLocation.SummaryAndDetails;
    })
    .WithReference(appdb)
    .WithReference(linkGeneratorApi)
    .WaitFor(linkGeneratorApi);
builder.AddProject<Projects.MTOA_TenantPicker>("mtoa-tenantpicker", launchProfileName: null)
    .WithHttpsEndpoint(name: "tpui", port: 7267, isProxied: false)
    .WithHttpHealthCheck("/health", endpointName: "tpui")
    .WithUrlForEndpoint("tpui", settings =>
    {
        settings.DisplayText = "Tenant picker Web UI";
        settings.DisplayLocation = UrlDisplayLocation.SummaryAndDetails;
    })
    .WithReference(appdb)
    .WithReference(webUI)
    .WaitFor(webUI);
builder.Build().Run();