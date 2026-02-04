using Microsoft.AspNetCore.Mvc;
using MTOA.Interfaces.General;

namespace MTOA.LinkGenerator.Api.Apis.General;

public static class GeneralApis
{
    public static async Task<IResult> SendingEmailAsync(
        [FromServices] IEmailService emailService,
        [FromServices] ISettingsService settingsService,
        [FromServices] ILogger logger)
    {
        var settings = await settingsService.GetAsync("");
        var fromEmail = settings.Data!.FromEmail;
        logger.LogInformation("Sending email from {EmailFrom}",fromEmail);
        return Results.Ok();
    }
}