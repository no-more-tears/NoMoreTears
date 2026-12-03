namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Policies.CreatePolicy;

public sealed class CreatePolicyEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Base, CreatePolicyHandler.Handle)
            .WithName(EndpointName.CreatePolicy)
            .WithTags(EndpointTag.Policies)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformAdministrator)));
    }
}