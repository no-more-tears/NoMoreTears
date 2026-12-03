using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDistributions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support.GetDistributions;

public static class GetDistributionsHandler
{
    public static async Task<IResult> Handle(
        [FromQuery] Guid? requestId,
        [FromQuery] Guid? masterId,
        [FromQuery] string? status,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetDistributionsQuery(requestId, masterId, status, pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}