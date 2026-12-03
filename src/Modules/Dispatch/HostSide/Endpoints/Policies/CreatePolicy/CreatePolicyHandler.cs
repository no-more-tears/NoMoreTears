using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.CreatePolicy;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies.CreatePolicy;

public static class CreatePolicyHandler
{
    public static async Task<IResult> Handle(
        [FromBody] CreatePolicyRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new CreatePolicyCommand(currentUserSession.GetRequiredUserId(), request);

        var response = await sender.Send(command, cancellationToken);

        return Results.CreatedAtRoute(EndpointName.GetPolicy, new { policyId = response.Id }, response);
    }
}