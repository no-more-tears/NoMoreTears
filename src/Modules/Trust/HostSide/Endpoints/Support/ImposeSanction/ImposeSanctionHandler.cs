using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ImposeSanction;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.ImposeSanction;

public static class ImposeSanctionHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromBody] ImposeSanctionRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ImposeSanctionCommand(currentUserSession.GetRequiredUserId(), incidentId, request.SubjectRole, request.Step, request.Justification);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}