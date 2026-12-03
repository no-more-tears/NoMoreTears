using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftSanction;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.LiftSanction;

public static class LiftSanctionHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid sanctionId,
        [FromBody] JustificationRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new LiftSanctionCommand(currentUserSession.GetRequiredUserId(), currentUserSession.IsAdministrator(), sanctionId, request.Justification);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}