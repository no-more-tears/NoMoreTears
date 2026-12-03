using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetIncident;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetIncident;

public static class GetIncidentHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid incidentId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetIncidentQuery(incidentId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}