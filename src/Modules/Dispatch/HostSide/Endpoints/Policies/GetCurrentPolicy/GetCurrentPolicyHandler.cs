using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetCurrentPolicy;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies.GetCurrentPolicy;

public static class GetCurrentPolicyHandler
{
    public static async Task<IResult> Handle(
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetCurrentPolicyQuery();

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}