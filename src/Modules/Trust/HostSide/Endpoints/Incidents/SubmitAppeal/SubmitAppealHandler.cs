using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitAppeal;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.SubmitAppeal;

public static class SubmitAppealHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromBody] StatementRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new SubmitAppealCommand(currentUserSession.GetRequiredUserId(), incidentId, request.Statement);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}