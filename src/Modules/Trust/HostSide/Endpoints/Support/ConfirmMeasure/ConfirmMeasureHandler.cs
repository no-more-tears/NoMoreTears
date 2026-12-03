using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ConfirmMeasure;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.ConfirmMeasure;

public static class ConfirmMeasureHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid measureId,
        [FromBody] JustificationRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ConfirmMeasureCommand(currentUserSession.GetRequiredUserId(), currentUserSession.IsAdministrator(), measureId, request.Justification);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}