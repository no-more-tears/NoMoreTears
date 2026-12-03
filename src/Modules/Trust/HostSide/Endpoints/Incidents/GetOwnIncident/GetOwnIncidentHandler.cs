using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncident;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Incidents.GetOwnIncident;

public static class GetOwnIncidentHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetOwnIncidentQuery(currentUserSession.GetRequiredUserId(), incidentId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}