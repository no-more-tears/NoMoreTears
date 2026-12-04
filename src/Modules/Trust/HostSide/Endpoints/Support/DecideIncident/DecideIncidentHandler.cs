using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideIncident;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.DecideIncident;

public static class DecideIncidentHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromBody] DecisionRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new DecideIncidentCommand(currentUserSession.GetRequiredUserId(), currentUserSession.IsAdministrator(), incidentId, request.Outcome, request.Justification);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}