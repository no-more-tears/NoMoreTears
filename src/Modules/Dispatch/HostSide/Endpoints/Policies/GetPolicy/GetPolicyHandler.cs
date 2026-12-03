using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicy;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies.GetPolicy;

public static class GetPolicyHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid policyId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetPolicyQuery(policyId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}