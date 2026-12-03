using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ConfirmStepUp;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support.ConfirmStepUp;

public static class ConfirmStepUpHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid masterId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ConfirmStepUpCommand(masterId, currentUserSession.GetRequiredUserId());

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}