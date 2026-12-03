using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ContestMeasure;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Measures.ContestMeasure;

public static class ContestMeasureHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid measureId,
        [FromBody] StatementRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ContestMeasureCommand(currentUserSession.GetRequiredUserId(), measureId, request.Statement);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}