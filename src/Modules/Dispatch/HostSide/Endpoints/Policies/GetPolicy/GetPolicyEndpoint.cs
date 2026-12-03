namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies.GetPolicy;

public sealed class GetPolicyEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Policy, GetPolicyHandler.Handle)
            .WithName(EndpointName.GetPolicy)
            .WithTags(EndpointTag.Policies)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}