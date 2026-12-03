using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.LiftMeasure;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.LiftMeasure;

public static class LiftMeasureHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid measureId,
        [FromBody] JustificationRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new LiftMeasureCommand(currentUserSession.GetRequiredUserId(), currentUserSession.IsAdministrator(), measureId, request.Justification);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}