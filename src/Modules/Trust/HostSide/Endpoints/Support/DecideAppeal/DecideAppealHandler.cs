using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideAppeal;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.DecideAppeal;

public static class DecideAppealHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromBody] DecisionRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new DecideAppealCommand(currentUserSession.GetRequiredUserId(), incidentId, request.Outcome, request.Justification);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}