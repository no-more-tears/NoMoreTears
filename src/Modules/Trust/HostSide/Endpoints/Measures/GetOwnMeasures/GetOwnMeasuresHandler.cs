using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnMeasures;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Measures.GetOwnMeasures;

public static class GetOwnMeasuresHandler
{
    public static async Task<IResult> Handle(
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetOwnMeasuresQuery(currentUserSession.GetRequiredUserId(), pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}