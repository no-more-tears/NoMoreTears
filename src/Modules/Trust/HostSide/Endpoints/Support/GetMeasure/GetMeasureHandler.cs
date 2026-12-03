using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasure;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetMeasure;

public static class GetMeasureHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid measureId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetMeasureQuery(measureId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}