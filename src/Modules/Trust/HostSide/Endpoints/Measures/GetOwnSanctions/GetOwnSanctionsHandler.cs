using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnSanctions;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Measures.GetOwnSanctions;

public static class GetOwnSanctionsHandler
{
    public static async Task<IResult> Handle(
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetOwnSanctionsQuery(currentUserSession.GetRequiredUserId(), pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}