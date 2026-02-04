#region Namespaces

using System.Data;
using System.IO.Compression;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.ServiceDiscovery;
using MTOA.Data.SQL.General;
using MTOA.Data.SQL.Read;
using MTOA.GeneralServices;
using MTOA.Interfaces.General;
using MTOA.Interfaces.Read;
using MTOA.Shared.General;
using MTOA.Shared.Options;
using MTOA.Shared.Tenant;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

#endregion

namespace MTOA.ServiceDefaults;

public static class ServiceDefaultsExtensions
{
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        public TBuilder AddServiceDefaults()
        {
            builder.ConfigureOpenTelemetry();
            builder.AddDefaultHealthChecks();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ITenantContext, TenantContext>();
            builder.Services.AddTransient<TenantContextMiddleware>();
            builder.Services.AddResponseCompression(options => options.Providers.Add<GzipCompressionProvider>());
            builder.Services.Configure<GzipCompressionProviderOptions>(compressionOptions =>
                compressionOptions.Level = CompressionLevel.Optimal);
            builder.Services.AddServiceDiscovery();
            builder.Services.AddMemoryCache();
            builder.Services.ConfigureHttpClientDefaults(http =>
            {
                http.AddStandardResilienceHandler();
                http.AddServiceDiscovery();
            });

            builder.Services.Configure<ServiceDiscoveryOptions>(options => { options.AllowedSchemes = ["https"]; });
            builder.Services.AddAuthorization();
            return builder;
        }

        public TBuilder AddCorsDefault(string policyName = "")
        {
            if (string.IsNullOrEmpty(policyName))
                policyName = GeneralStrings.CorsPolicyFrontEnd;
            var allowedOrigins = builder.Configuration
                .GetSection(CorsOptions.SectionName)
                .Get<CorsOptions>()!;

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(policyName, policy =>
                {
                    policy.WithOrigins(allowedOrigins.AllowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                    // If you need cookies/auth headers from the browser, also:
                    // policy.AllowCredentials();
                    // Note: With credentials, you MUST specify explicit origins (no "*")
                });
            });
            return builder;
        }

        public TBuilder AddDataServicesDefault()
        {
            var dataOptions = builder.Configuration.GetSection(DataOptions.SectionName).Get<DataOptions>()!;
            if (DataSourceService.From(dataOptions.DataSource) == DataSourceService.Default)
            {
                builder.Services.AddSingleton<IDbConnection>(_ =>
                    new SqlConnection(dataOptions.ConnectionString));
                builder.Services.AddScoped<ISettingsService, SettingsService>();
                builder.Services.AddScoped<IGroupReadRepository, GroupReadRepository>();
                builder.Services.AddScoped<IGroupRepository, GroupRepository>();
                builder.Services.AddScoped<ITenantReadRepository, TenantReadRepository>();
            }
            else
            {
                throw new NotSupportedException("Services are not implemented");
            }

            var emailOptions = builder.Configuration.GetSection(EmailOptions.SectionName).Get<EmailOptions>()!;
            //adding email service
            builder.Services.AddScoped<IEmailService, AcsEmailService>(_ =>
                new AcsEmailService(emailOptions.ConnectionString,
                    builder.Services.BuildServiceProvider().GetRequiredService<ILogger<AcsEmailService>>()));
            //general services
            builder.Services.AddSingleton<PdfFileGeneration>();
            return builder;
        }

        public TBuilder AddDataServicesForFrontend()
        {
            var dataOptions = builder.Configuration.GetSection(DataOptions.SectionName).Get<DataOptions>()!;
            if (DataSourceService.From(dataOptions.DataSource) == DataSourceService.Default)
            {
                builder.Services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
                builder.Services.AddScoped<IUserService, PhraseUserService>();
            }
            else
            {
                throw new NotSupportedException("Services are not implemented");
            }

            return builder;
        }

        public TBuilder AddOptionsDefault()
        {
            builder.Services.AddOptions<DataOptions>()
                .Bind(builder.Configuration.GetSection(DataOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            builder.Services.AddOptions<EmailOptions>()
                .Bind(builder.Configuration.GetSection(EmailOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            builder.Services.AddOptions<AuthApiOptions>()
                .Bind(builder.Configuration.GetSection(AuthApiOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            builder.Services.AddOptions<AzureWebRestApi>()
                .Bind(builder.Configuration.GetSection(AzureWebRestApi.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            return builder;
        }

        private TBuilder ConfigureOpenTelemetry()
        {
            builder.Logging.AddOpenTelemetry(logging =>
            {
                logging.IncludeFormattedMessage = true;
                logging.IncludeScopes = true;
            });

            builder.Services.AddOpenTelemetry()
                .WithMetrics(metrics =>
                {
                    metrics.AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddRuntimeInstrumentation();
                })
                .WithTracing(tracing =>
                {
                    tracing.AddSource(builder.Environment.ApplicationName)
                        .AddAspNetCoreInstrumentation(defaultTracing =>
                            defaultTracing.Filter = context =>
                                !context.Request.Path.StartsWithSegments(GeneralStrings.HealthEndpointPath)
                                && !context.Request.Path.StartsWithSegments(GeneralStrings.AlivenessEndpointPath)
                        ).AddHttpClientInstrumentation();
                });

            builder.AddOpenTelemetryExporters();
            return builder;
        }

        private TBuilder AddOpenTelemetryExporters()
        {
            var hasOtlpExporterUrlDefined =
                !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);

            if (hasOtlpExporterUrlDefined) builder.Services.AddOpenTelemetry().UseOtlpExporter();

            if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
                builder.Services.AddOpenTelemetry().UseAzureMonitor();

            return builder;
        }

        private TBuilder AddDefaultHealthChecks()
        {
            builder.Services.AddHealthChecks()
                .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

            return builder;
        }
    }

    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        app.MapHealthChecks(GeneralStrings.HealthEndpointPath)
            .AllowAnonymous();
        app.MapHealthChecks(GeneralStrings.AlivenessEndpointPath, new HealthCheckOptions
        {
            Predicate = r => r.Tags.Contains("live")
        }).AllowAnonymous();
        return app;
    }
}