namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies.GetPolicies;

public sealed class GetPoliciesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Base, GetPoliciesHandler.Handle)
            .WithName(EndpointName.GetPolicies)
            .WithTags(EndpointTag.Policies)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}