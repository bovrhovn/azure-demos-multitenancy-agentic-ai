using MTOA.Shared.Routes;

namespace MTOA.LinkGenerator.Api.Apis.General;

public static class GeneralApiGroup
{
    public static RouteGroupBuilder MapGeneralApis(this RouteGroupBuilder group)
    {
        group.MapPost($"/{ApiRouteNames.EmailBaseRoute}",
                GeneralApis.SendingEmailAsync)
            .WithSummary("Send an email using the email service.")
            .WithDescription("Sends an email using the configured email service.")
            .WithName("SendingEmailAsync")
            .WithTags("General", "email", "post");
        return group;
    }
}