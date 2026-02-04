using MTOA.Shared.Routes;

namespace MTOA.LinkGenerator.Api.Apis.Generation;

public static class LinkGenerationApiGroup
{
    public static RouteGroupBuilder MapLinkGenerationApis(this RouteGroupBuilder group)
    {
        group.MapPost($"/{ApiRouteNames.LinkGenerationRoute}",
                GenerateLinksApis.GenerateLinksWithMCP)
            .Produces<List<ResponseLinkGeneration>>()
            .WithSummary("generate links based on provided category and topics.")
            .WithDescription("Generates links using the MCP model based on the specified category and topics.")
            .WithName("GenerateLinksWithMCP")
            .WithTags("generation", "links", "post");
        group.MapPost($"/{ApiRouteNames.PdfGenerationRoute}",
                GenerateLinksApis.GeneratePdfAsync)
            .Produces<byte[]>()
            .WithSummary("generate pdf document with links.")
            .WithDescription("Generates a PDF document containing links based on the specified category and topics.")
            .WithName("GeneratePdfAsync")
            .WithTags("generation", "pdf", "post");
        return group;
    }
}