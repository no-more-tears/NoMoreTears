namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies.GetCurrentPolicy;

public sealed class GetCurrentPolicyEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Current, GetCurrentPolicyHandler.Handle)
            .WithName(EndpointName.GetCurrentPolicy)
            .WithTags(EndpointTag.Policies)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}