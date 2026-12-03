using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDispatchMaster;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support.GetDispatchMaster;

public static class GetDispatchMasterHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid masterId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetDispatchMasterQuery(masterId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}