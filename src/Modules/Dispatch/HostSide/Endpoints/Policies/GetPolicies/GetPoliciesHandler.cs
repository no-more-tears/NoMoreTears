using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicies;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies.GetPolicies;

public static class GetPoliciesHandler
{
    public static async Task<IResult> Handle(
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetPoliciesQuery(pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}