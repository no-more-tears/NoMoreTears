using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetIncidents;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetIncidents;

public static class GetIncidentsHandler
{
    public static async Task<IResult> Handle(
        [FromQuery] string? status,
        [FromQuery] string? kind,
        [FromQuery] Guid? participantId,
        [FromQuery] Guid? requestId,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetIncidentsQuery(status, kind, participantId, requestId, pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}