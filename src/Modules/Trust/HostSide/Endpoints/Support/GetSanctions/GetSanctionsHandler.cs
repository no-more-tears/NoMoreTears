using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetSanctions;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetSanctions;

public static class GetSanctionsHandler
{
    public static async Task<IResult> Handle(
        [FromQuery] Guid? subjectId,
        [FromQuery] bool? isActive,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetSanctionsQuery(subjectId, isActive, pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}