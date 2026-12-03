using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasures;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetMeasures;

public static class GetMeasuresHandler
{
    public static async Task<IResult> Handle(
        [FromQuery] string? status,
        [FromQuery] string? rule,
        [FromQuery] Guid? subjectId,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetMeasuresQuery(status, rule, subjectId, pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}