using Microsoft.AspNetCore.Mvc;
using MTOA.GeneralServices;
using MTOA.Interfaces.Generation;
using MTOA.Interfaces.Read;

namespace MTOA.LinkGenerator.Api.Apis.Generation;

public static class GenerateLinksApis
{
    public static async Task<IResult> GenerateLinksWithMCP(
        [FromServices] ILinkGenerationService linkGenerationService,
        [FromServices] ILogger logger,
        [FromBody] RequestLinkGeneration requestLinkGeneration)
    {
        logger.LogInformation("Loading link recommendations for {Category}", requestLinkGeneration.Category);
        var links = new List<ResponseLinkGeneration>();
        var returnedList = await linkGenerationService.GetLinksAsync(requestLinkGeneration.Category,
            requestLinkGeneration.Topics.ToList());
        for (var currentIndex = 0; currentIndex < returnedList.Count; currentIndex++)
        {
            var item = returnedList[currentIndex];
            links.Add(new ResponseLinkGeneration
            {
                Title = item.Title,
                Index = currentIndex,
                LinkUrl = item.Url,
                Description = item.Description,
                DatePublished = item.LastUpdated.ToShortDateString()
            });
        }

        logger.LogInformation("Returning {Count} link recommendations for {Category}", returnedList.Count,
            requestLinkGeneration.Category);
        return Results.Ok(links);
    }

    public static async Task<IResult> GeneratePdfAsync([FromServices] ILogger logger,
        [FromServices] PdfFileGeneration pdfGeneration,
        [FromServices] IGroupReadRepository groupReadRepository,
        [FromServices] ILinkGenerationService linkGenerationService,
        [FromBody] RequestPdfGeneration requestPdfGeneration)
    {
        logger.LogInformation("Generating PDF document with group {GroupId}", requestPdfGeneration.GroupId);
        var group = await groupReadRepository.GetAsync(requestPdfGeneration.GroupId);
        if (!group.HasBeenFound)
        {
            logger.LogCritical("Group with id {GroupId} not found", requestPdfGeneration.GroupId);
            return Results.NotFound();
        }

        var groupData = group.Data!;
        logger.LogInformation("Group {GroupName} is starting to generate.", groupData.Name);

        var linkSummary = await linkGenerationService.GenerateSummaryAsync(groupData.LinkItems
            .Select(currentLink => currentLink.SourceLink)
            .ToList());
        
        var data = await pdfGeneration.GetPdfAsync(groupData.Name, linkSummary);
        return Results.File(data, "application/pdf", $"{groupData.Name}.pdf");
    }
}