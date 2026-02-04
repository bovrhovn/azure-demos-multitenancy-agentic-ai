using Microsoft.Extensions.Options;
using MTOA.Shared.Options;

namespace MTOA.LinkGenerator.Api.ApiAuth;

public sealed class ApiKeyEndpointFilter(IOptions<AuthApiOptions> options) : IEndpointFilter
{
    private readonly AuthApiOptions _opts = options.Value;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;

        if (!http.Request.Headers.TryGetValue(AuthApiOptions.ApiKeyHeaderName, out var extracted))
            return Results.Unauthorized(); // or Results.Json("Api Key is missing", statusCode: 401)

        if (string.IsNullOrWhiteSpace(_opts.ApiKey) || !string.Equals(_opts.ApiKey, extracted, StringComparison.Ordinal))
            return Results.Unauthorized(); // or Results.Json("Api Key is not valid", statusCode: 401)

        return await next(context);
    }
}