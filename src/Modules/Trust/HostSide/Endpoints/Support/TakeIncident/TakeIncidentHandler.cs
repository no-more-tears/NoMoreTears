using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.TakeIncident;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.TakeIncident;

public static class TakeIncidentHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new TakeIncidentCommand(currentUserSession.GetRequiredUserId(), incidentId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}