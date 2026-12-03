using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterProfile;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews.GetMasterProfile;

public static class GetMasterProfileHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid masterId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetMasterProfileQuery(masterId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}