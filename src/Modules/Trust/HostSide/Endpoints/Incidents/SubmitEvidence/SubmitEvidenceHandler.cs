using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.SubmitEvidence;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.SubmitEvidence;

public static class SubmitEvidenceHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromBody] SubmitEvidenceRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new SubmitEvidenceCommand(currentUserSession.GetRequiredUserId(), incidentId, request.Statement, request.FileIds);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}